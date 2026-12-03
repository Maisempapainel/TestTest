using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D25 RID: 3365
	public class OptionsModelBase<T, TD> : PersistedDataModel<T, TD> where T : PersistedDataModel<T, TD> where TD : PersistedDataSet
	{
		// Token: 0x0601163F RID: 71231 RVA: 0x00464D14 File Offset: 0x00462F14
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsModelBase()
		{
			Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "OptionsModelBase`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TD>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr);
			OptionsModelBase<T, TD>.NativeFieldInfoPtr_optionsById = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr, "optionsById");
			OptionsModelBase<T, TD>.NativeMethodInfoPtr__ctor_Protected_Void_IEnumerable_1_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr, 100697482);
			OptionsModelBase<T, TD>.NativeMethodInfoPtr_PushSetting_Protected_Void_OptionItemDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr, 100697483);
			OptionsModelBase<T, TD>.NativeMethodInfoPtr_ResetAll_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr, 100697484);
			OptionsModelBase<T, TD>.NativeMethodInfoPtr_GetOptionModelsFromDefinitionList_Public_IEnumerable_1_OptionsItemModel_IEnumerable_1_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr, 100697485);
			OptionsModelBase<T, TD>.NativeMethodInfoPtr_GetOptionModelFromDefinition_Public_OptionsItemModel_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr, 100697486);
			OptionsModelBase<T, TD>.NativeMethodInfoPtr_TryGetOptionsModelFromDefinition_NoRebuild_Public_OptionsItemModel_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr, 100697487);
		}

		// Token: 0x06011640 RID: 71232 RVA: 0x00464E20 File Offset: 0x00463020
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 348561, RefRangeEnd = 348564, XrefRangeStart = 348510, XrefRangeEnd = 348561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsModelBase(IEnumerable<OptionsItemDefinition> optionsItemDefinitions) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemDefinitions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.NativeMethodInfoPtr__ctor_Protected_Void_IEnumerable_1_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011641 RID: 71233 RVA: 0x00464E6C File Offset: 0x0046306C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348576, RefRangeEnd = 348578, XrefRangeStart = 348564, XrefRangeEnd = 348576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushSetting(OptionItemDataV01 option)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.NativeMethodInfoPtr_PushSetting_Protected_Void_OptionItemDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011642 RID: 71234 RVA: 0x00464EB0 File Offset: 0x004630B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348578, XrefRangeEnd = 348595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetAll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.NativeMethodInfoPtr_ResetAll_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011643 RID: 71235 RVA: 0x00464EE4 File Offset: 0x004630E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 348629, RefRangeEnd = 348632, XrefRangeStart = 348595, XrefRangeEnd = 348629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<OptionsItemModel> GetOptionModelsFromDefinitionList(IEnumerable<OptionsItemDefinition> definitions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definitions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.NativeMethodInfoPtr_GetOptionModelsFromDefinitionList_Public_IEnumerable_1_OptionsItemModel_IEnumerable_1_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<OptionsItemModel>>(intPtr3) : null;
		}

		// Token: 0x06011644 RID: 71236 RVA: 0x00464F34 File Offset: 0x00463134
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348635, RefRangeEnd = 348636, XrefRangeStart = 348632, XrefRangeEnd = 348635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsItemModel GetOptionModelFromDefinition(OptionsItemDefinition def)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.NativeMethodInfoPtr_GetOptionModelFromDefinition_Public_OptionsItemModel_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr3) : null;
		}

		// Token: 0x06011645 RID: 71237 RVA: 0x00464F84 File Offset: 0x00463184
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348639, RefRangeEnd = 348640, XrefRangeStart = 348636, XrefRangeEnd = 348639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsItemModel TryGetOptionsModelFromDefinition_NoRebuild(OptionsItemDefinition def)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.NativeMethodInfoPtr_TryGetOptionsModelFromDefinition_NoRebuild_Public_OptionsItemModel_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr3) : null;
		}

		// Token: 0x06011646 RID: 71238 RVA: 0x000950B5 File Offset: 0x000932B5
		public OptionsModelBase(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059E9 RID: 23017
		// (get) Token: 0x06011647 RID: 71239 RVA: 0x00464FD4 File Offset: 0x004631D4
		// (set) Token: 0x06011648 RID: 71240 RVA: 0x000950BE File Offset: 0x000932BE
		public unsafe Dictionary<string, OptionsItemModel> optionsById
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsModelBase<T, TD>.NativeFieldInfoPtr_optionsById);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, OptionsItemModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsModelBase<T, TD>.NativeFieldInfoPtr_optionsById), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B4B7 RID: 46263
		private static readonly IntPtr NativeFieldInfoPtr_optionsById;

		// Token: 0x0400B4B8 RID: 46264
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IEnumerable_1_OptionsItemDefinition_0;

		// Token: 0x0400B4B9 RID: 46265
		private static readonly IntPtr NativeMethodInfoPtr_PushSetting_Protected_Void_OptionItemDataV01_0;

		// Token: 0x0400B4BA RID: 46266
		private static readonly IntPtr NativeMethodInfoPtr_ResetAll_Public_Void_0;

		// Token: 0x0400B4BB RID: 46267
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionModelsFromDefinitionList_Public_IEnumerable_1_OptionsItemModel_IEnumerable_1_OptionsItemDefinition_0;

		// Token: 0x0400B4BC RID: 46268
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionModelFromDefinition_Public_OptionsItemModel_OptionsItemDefinition_0;

		// Token: 0x0400B4BD RID: 46269
		private static readonly IntPtr NativeMethodInfoPtr_TryGetOptionsModelFromDefinition_NoRebuild_Public_OptionsItemModel_OptionsItemDefinition_0;

		// Token: 0x02001885 RID: 6277
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.OptionsModelBase`2+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019BDB RID: 105435 RVA: 0x005FC71C File Offset: 0x005FA91C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsModelBase<T, TD>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TD>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr);
				OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr, "<>9");
				OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr, "<>9__1_0");
				OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr, "<>9__1_1");
				OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr, "<>9__1_2");
				OptionsModelBase<T, TD>.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr, 100697489);
				OptionsModelBase<T, TD>.__c.NativeMethodInfoPtr___ctor_b__1_0_Internal_OptionsItemModel_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr, 100697490);
				OptionsModelBase<T, TD>.__c.NativeMethodInfoPtr___ctor_b__1_1_Internal_String_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr, 100697491);
				OptionsModelBase<T, TD>.__c.NativeMethodInfoPtr___ctor_b__1_2_Internal_OptionsItemModel_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr, 100697492);
			}

			// Token: 0x06019BDC RID: 105436 RVA: 0x005FC834 File Offset: 0x005FAA34
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsModelBase<T, TD>.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BDD RID: 105437 RVA: 0x005FC870 File Offset: 0x005FAA70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionsItemModel __ctor_b__1_0(OptionsItemDefinition optionsItem)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.__c.NativeMethodInfoPtr___ctor_b__1_0_Internal_OptionsItemModel_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr3) : null;
			}

			// Token: 0x06019BDE RID: 105438 RVA: 0x005FC8C0 File Offset: 0x005FAAC0
			[CallerCount(0)]
			public unsafe string __ctor_b__1_1(OptionsItemModel optionsItemModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.__c.NativeMethodInfoPtr___ctor_b__1_1_Internal_String_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019BDF RID: 105439 RVA: 0x005FC908 File Offset: 0x005FAB08
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionsItemModel __ctor_b__1_2(OptionsItemModel optionsItemModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModelBase<T, TD>.__c.NativeMethodInfoPtr___ctor_b__1_2_Internal_OptionsItemModel_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr3) : null;
			}

			// Token: 0x06019BE0 RID: 105440 RVA: 0x000D6FE2 File Offset: 0x000D51E2
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008316 RID: 33558
			// (get) Token: 0x06019BE1 RID: 105441 RVA: 0x005FC958 File Offset: 0x005FAB58
			// (set) Token: 0x06019BE2 RID: 105442 RVA: 0x000D6FEB File Offset: 0x000D51EB
			public unsafe static OptionsModelBase<T, TD>.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsModelBase<T, TD>.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008317 RID: 33559
			// (get) Token: 0x06019BE3 RID: 105443 RVA: 0x005FC980 File Offset: 0x005FAB80
			// (set) Token: 0x06019BE4 RID: 105444 RVA: 0x000D6FFD File Offset: 0x000D51FD
			public unsafe static Func<OptionsItemDefinition, OptionsItemModel> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemDefinition, OptionsItemModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008318 RID: 33560
			// (get) Token: 0x06019BE5 RID: 105445 RVA: 0x005FC9A8 File Offset: 0x005FABA8
			// (set) Token: 0x06019BE6 RID: 105446 RVA: 0x000D700F File Offset: 0x000D520F
			public unsafe static Func<OptionsItemModel, string> __9__1_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008319 RID: 33561
			// (get) Token: 0x06019BE7 RID: 105447 RVA: 0x005FC9D0 File Offset: 0x005FABD0
			// (set) Token: 0x06019BE8 RID: 105448 RVA: 0x000D7021 File Offset: 0x000D5221
			public unsafe static Func<OptionsItemModel, OptionsItemModel> __9__1_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, OptionsItemModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsModelBase<T, TD>.__c.NativeFieldInfoPtr___9__1_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040109E0 RID: 68064
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040109E1 RID: 68065
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x040109E2 RID: 68066
			private static readonly IntPtr NativeFieldInfoPtr___9__1_1;

			// Token: 0x040109E3 RID: 68067
			private static readonly IntPtr NativeFieldInfoPtr___9__1_2;

			// Token: 0x040109E4 RID: 68068
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040109E5 RID: 68069
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_0_Internal_OptionsItemModel_OptionsItemDefinition_0;

			// Token: 0x040109E6 RID: 68070
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_1_Internal_String_OptionsItemModel_0;

			// Token: 0x040109E7 RID: 68071
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_2_Internal_OptionsItemModel_OptionsItemModel_0;
		}
	}
}
