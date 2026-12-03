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
	// Token: 0x02000D19 RID: 3353
	public class GameSettingsModel : OptionsModelBase<GameSettingsModel, GameSettingsV01>
	{
		// Token: 0x06011575 RID: 71029 RVA: 0x00461BC8 File Offset: 0x0045FDC8
		// Note: this type is marked as 'beforefieldinit'.
		static GameSettingsModel()
		{
			Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "GameSettingsModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr);
			GameSettingsModel.NativeFieldInfoPtr_gameIconDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr, "gameIconDefinition");
			GameSettingsModel.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr, 100697352);
			GameSettingsModel.NativeMethodInfoPtr_SetGameIconForNewGame_Public_Void_GameIconDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr, 100697353);
			GameSettingsModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_GameSettingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr, 100697354);
			GameSettingsModel.NativeMethodInfoPtr_Push_Public_Void_GameSettingsV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr, 100697355);
			GameSettingsModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_GameSettingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr, 100697356);
			GameSettingsModel.NativeMethodInfoPtr_Pull_Public_Void_GameSettingsV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr, 100697357);
		}

		// Token: 0x06011576 RID: 71030 RVA: 0x00461C84 File Offset: 0x0045FE84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347715, RefRangeEnd = 347716, XrefRangeStart = 347712, XrefRangeEnd = 347715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSettingsModel(IEnumerable<OptionsItemDefinition> optionsItemDefinitions) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemDefinitions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsModel.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011577 RID: 71031 RVA: 0x00461CD0 File Offset: 0x0045FED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameIconForNewGame(GameIconDefinition icon)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(icon);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsModel.NativeMethodInfoPtr_SetGameIconForNewGame_Public_Void_GameIconDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011578 RID: 71032 RVA: 0x00461D14 File Offset: 0x0045FF14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347716, XrefRangeEnd = 347722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Push(GameSettingsV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSettingsModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_GameSettingsV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011579 RID: 71033 RVA: 0x00461D64 File Offset: 0x0045FF64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 347789, RefRangeEnd = 347791, XrefRangeStart = 347722, XrefRangeEnd = 347789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(GameSettingsV01 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsModel.NativeMethodInfoPtr_Push_Public_Void_GameSettingsV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601157A RID: 71034 RVA: 0x00461DB8 File Offset: 0x0045FFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347791, XrefRangeEnd = 347797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Pull(GameSettingsV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSettingsModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_GameSettingsV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601157B RID: 71035 RVA: 0x00461E08 File Offset: 0x00460008
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 347850, RefRangeEnd = 347853, XrefRangeStart = 347797, XrefRangeEnd = 347850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(GameSettingsV01 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsModel.NativeMethodInfoPtr_Pull_Public_Void_GameSettingsV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601157C RID: 71036 RVA: 0x00094BEC File Offset: 0x00092DEC
		public GameSettingsModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059B8 RID: 22968
		// (get) Token: 0x0601157D RID: 71037 RVA: 0x00461E5C File Offset: 0x0046005C
		// (set) Token: 0x0601157E RID: 71038 RVA: 0x00094BF5 File Offset: 0x00092DF5
		public unsafe GameIconDefinition gameIconDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsModel.NativeFieldInfoPtr_gameIconDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsModel.NativeFieldInfoPtr_gameIconDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B42B RID: 46123
		private static readonly IntPtr NativeFieldInfoPtr_gameIconDefinition;

		// Token: 0x0400B42C RID: 46124
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionsItemDefinition_0;

		// Token: 0x0400B42D RID: 46125
		private static readonly IntPtr NativeMethodInfoPtr_SetGameIconForNewGame_Public_Void_GameIconDefinition_0;

		// Token: 0x0400B42E RID: 46126
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Virtual_Void_GameSettingsV01_0;

		// Token: 0x0400B42F RID: 46127
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_GameSettingsV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B430 RID: 46128
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Virtual_Void_GameSettingsV01_0;

		// Token: 0x0400B431 RID: 46129
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_GameSettingsV01_ISaveReferenceTranslation_0;

		// Token: 0x0200187E RID: 6270
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GameSettingsModel+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x06019B9E RID: 105374 RVA: 0x005FBBC4 File Offset: 0x005F9DC4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameSettingsModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr);
				GameSettingsModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr, "<>9");
				GameSettingsModel.__c.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr, "<>9__4_0");
				GameSettingsModel.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr, "<>9__6_0");
				GameSettingsModel.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr, "<>9__6_1");
				GameSettingsModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr, 100697359);
				GameSettingsModel.__c.NativeMethodInfoPtr__Push_b__4_0_Internal_Boolean_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr, 100697360);
				GameSettingsModel.__c.NativeMethodInfoPtr__Pull_b__6_0_Internal_Boolean_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr, 100697361);
				GameSettingsModel.__c.NativeMethodInfoPtr__Pull_b__6_1_Internal_OptionItemDataV01_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr, 100697362);
			}

			// Token: 0x06019B9F RID: 105375 RVA: 0x005FBC90 File Offset: 0x005F9E90
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSettingsModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BA0 RID: 105376 RVA: 0x005FBCCC File Offset: 0x005F9ECC
			[CallerCount(0)]
			public unsafe bool _Push_b__4_0(OptionsItemModel optionItem)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionItem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsModel.__c.NativeMethodInfoPtr__Push_b__4_0_Internal_Boolean_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019BA1 RID: 105377 RVA: 0x005FBD1C File Offset: 0x005F9F1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347707, XrefRangeEnd = 347708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Pull_b__6_0(OptionsItemModel item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsModel.__c.NativeMethodInfoPtr__Pull_b__6_0_Internal_Boolean_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019BA2 RID: 105378 RVA: 0x005FBD6C File Offset: 0x005F9F6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347708, XrefRangeEnd = 347712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionItemDataV01 _Pull_b__6_1(OptionsItemModel optionItemModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionItemModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsModel.__c.NativeMethodInfoPtr__Pull_b__6_1_Internal_OptionItemDataV01_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionItemDataV01>(intPtr3) : null;
			}

			// Token: 0x06019BA3 RID: 105379 RVA: 0x000D6E3A File Offset: 0x000D503A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700830B RID: 33547
			// (get) Token: 0x06019BA4 RID: 105380 RVA: 0x005FBDBC File Offset: 0x005F9FBC
			// (set) Token: 0x06019BA5 RID: 105381 RVA: 0x000D6E43 File Offset: 0x000D5043
			public unsafe static GameSettingsModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameSettingsModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameSettingsModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700830C RID: 33548
			// (get) Token: 0x06019BA6 RID: 105382 RVA: 0x005FBDE4 File Offset: 0x005F9FE4
			// (set) Token: 0x06019BA7 RID: 105383 RVA: 0x000D6E55 File Offset: 0x000D5055
			public unsafe static Func<OptionsItemModel, bool> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameSettingsModel.__c.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameSettingsModel.__c.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700830D RID: 33549
			// (get) Token: 0x06019BA8 RID: 105384 RVA: 0x005FBE0C File Offset: 0x005FA00C
			// (set) Token: 0x06019BA9 RID: 105385 RVA: 0x000D6E67 File Offset: 0x000D5067
			public unsafe static Func<OptionsItemModel, bool> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameSettingsModel.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameSettingsModel.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700830E RID: 33550
			// (get) Token: 0x06019BAA RID: 105386 RVA: 0x005FBE34 File Offset: 0x005FA034
			// (set) Token: 0x06019BAB RID: 105387 RVA: 0x000D6E79 File Offset: 0x000D5079
			public unsafe static Func<OptionsItemModel, OptionItemDataV01> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameSettingsModel.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, OptionItemDataV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameSettingsModel.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040109BF RID: 68031
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040109C0 RID: 68032
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x040109C1 RID: 68033
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x040109C2 RID: 68034
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x040109C3 RID: 68035
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040109C4 RID: 68036
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__4_0_Internal_Boolean_OptionsItemModel_0;

			// Token: 0x040109C5 RID: 68037
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__6_0_Internal_Boolean_OptionsItemModel_0;

			// Token: 0x040109C6 RID: 68038
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__6_1_Internal_OptionItemDataV01_OptionsItemModel_0;
		}
	}
}
