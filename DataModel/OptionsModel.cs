using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D24 RID: 3364
	public class OptionsModel : OptionsModelBase<OptionsModel, OptionsV02>
	{
		// Token: 0x06011638 RID: 71224 RVA: 0x00464B20 File Offset: 0x00462D20
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsModel()
		{
			Il2CppClassPointerStore<OptionsModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "OptionsModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsModel>.NativeClassPtr);
			OptionsModel.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel>.NativeClassPtr, 100697472);
			OptionsModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionsV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel>.NativeClassPtr, 100697473);
			OptionsModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_OptionsV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel>.NativeClassPtr, 100697474);
			OptionsModel.NativeMethodInfoPtr_GetAllOptions_Public_IEnumerable_1_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel>.NativeClassPtr, 100697475);
			OptionsModel.NativeMethodInfoPtr_ResetProfile_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel>.NativeClassPtr, 100697476);
		}

		// Token: 0x06011639 RID: 71225 RVA: 0x00464BB4 File Offset: 0x00462DB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348378, RefRangeEnd = 348379, XrefRangeStart = 348375, XrefRangeEnd = 348378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsModel(IEnumerable<OptionsItemDefinition> optionsItemDefinitions) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemDefinitions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModel.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601163A RID: 71226 RVA: 0x00464C00 File Offset: 0x00462E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348379, XrefRangeEnd = 348435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Push(OptionsV02 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionsV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601163B RID: 71227 RVA: 0x00464C50 File Offset: 0x00462E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348435, XrefRangeEnd = 348478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Pull(OptionsV02 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_OptionsV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601163C RID: 71228 RVA: 0x00464CA0 File Offset: 0x00462EA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 348482, RefRangeEnd = 348485, XrefRangeStart = 348478, XrefRangeEnd = 348482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<OptionsItemModel> GetAllOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModel.NativeMethodInfoPtr_GetAllOptions_Public_IEnumerable_1_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<OptionsItemModel>>(intPtr3) : null;
		}

		// Token: 0x0601163D RID: 71229 RVA: 0x00464CE0 File Offset: 0x00462EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348509, RefRangeEnd = 348510, XrefRangeStart = 348485, XrefRangeEnd = 348509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetProfile()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModel.NativeMethodInfoPtr_ResetProfile_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601163E RID: 71230 RVA: 0x000950AC File Offset: 0x000932AC
		public OptionsModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400B4B2 RID: 46258
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionsItemDefinition_0;

		// Token: 0x0400B4B3 RID: 46259
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionsV02_0;

		// Token: 0x0400B4B4 RID: 46260
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Virtual_Void_OptionsV02_0;

		// Token: 0x0400B4B5 RID: 46261
		private static readonly IntPtr NativeMethodInfoPtr_GetAllOptions_Public_IEnumerable_1_OptionsItemModel_0;

		// Token: 0x0400B4B6 RID: 46262
		private static readonly IntPtr NativeMethodInfoPtr_ResetProfile_Public_Void_0;

		// Token: 0x02001884 RID: 6276
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.OptionsModel+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x06019BCD RID: 105421 RVA: 0x005FC484 File Offset: 0x005FA684
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr);
				OptionsModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr, "<>9");
				OptionsModel.__c.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr, "<>9__1_0");
				OptionsModel.__c.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr, "<>9__2_0");
				OptionsModel.__c.NativeFieldInfoPtr___9__2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr, "<>9__2_1");
				OptionsModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr, 100697478);
				OptionsModel.__c.NativeMethodInfoPtr__Push_b__1_0_Internal_Boolean_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr, 100697479);
				OptionsModel.__c.NativeMethodInfoPtr__Pull_b__2_0_Internal_Boolean_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr, 100697480);
				OptionsModel.__c.NativeMethodInfoPtr__Pull_b__2_1_Internal_OptionItemDataV01_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr, 100697481);
			}

			// Token: 0x06019BCE RID: 105422 RVA: 0x005FC550 File Offset: 0x005FA750
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BCF RID: 105423 RVA: 0x005FC58C File Offset: 0x005FA78C
			[CallerCount(0)]
			public unsafe bool _Push_b__1_0(OptionsItemModel optionItem)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionItem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModel.__c.NativeMethodInfoPtr__Push_b__1_0_Internal_Boolean_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019BD0 RID: 105424 RVA: 0x005FC5DC File Offset: 0x005FA7DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Pull_b__2_0(OptionsItemModel item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModel.__c.NativeMethodInfoPtr__Pull_b__2_0_Internal_Boolean_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019BD1 RID: 105425 RVA: 0x005FC62C File Offset: 0x005FA82C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348371, XrefRangeEnd = 348375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionItemDataV01 _Pull_b__2_1(OptionsItemModel optionItemModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionItemModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsModel.__c.NativeMethodInfoPtr__Pull_b__2_1_Internal_OptionItemDataV01_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionItemDataV01>(intPtr3) : null;
			}

			// Token: 0x06019BD2 RID: 105426 RVA: 0x000D6F91 File Offset: 0x000D5191
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008312 RID: 33554
			// (get) Token: 0x06019BD3 RID: 105427 RVA: 0x005FC67C File Offset: 0x005FA87C
			// (set) Token: 0x06019BD4 RID: 105428 RVA: 0x000D6F9A File Offset: 0x000D519A
			public unsafe static OptionsModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008313 RID: 33555
			// (get) Token: 0x06019BD5 RID: 105429 RVA: 0x005FC6A4 File Offset: 0x005FA8A4
			// (set) Token: 0x06019BD6 RID: 105430 RVA: 0x000D6FAC File Offset: 0x000D51AC
			public unsafe static Func<OptionsItemModel, bool> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsModel.__c.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsModel.__c.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008314 RID: 33556
			// (get) Token: 0x06019BD7 RID: 105431 RVA: 0x005FC6CC File Offset: 0x005FA8CC
			// (set) Token: 0x06019BD8 RID: 105432 RVA: 0x000D6FBE File Offset: 0x000D51BE
			public unsafe static Func<OptionsItemModel, bool> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsModel.__c.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsModel.__c.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008315 RID: 33557
			// (get) Token: 0x06019BD9 RID: 105433 RVA: 0x005FC6F4 File Offset: 0x005FA8F4
			// (set) Token: 0x06019BDA RID: 105434 RVA: 0x000D6FD0 File Offset: 0x000D51D0
			public unsafe static Func<OptionsItemModel, OptionItemDataV01> __9__2_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsModel.__c.NativeFieldInfoPtr___9__2_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, OptionItemDataV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsModel.__c.NativeFieldInfoPtr___9__2_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040109D8 RID: 68056
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040109D9 RID: 68057
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x040109DA RID: 68058
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040109DB RID: 68059
			private static readonly IntPtr NativeFieldInfoPtr___9__2_1;

			// Token: 0x040109DC RID: 68060
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040109DD RID: 68061
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__1_0_Internal_Boolean_OptionsItemModel_0;

			// Token: 0x040109DE RID: 68062
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__2_0_Internal_Boolean_OptionsItemModel_0;

			// Token: 0x040109DF RID: 68063
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__2_1_Internal_OptionItemDataV01_OptionsItemModel_0;
		}
	}
}
