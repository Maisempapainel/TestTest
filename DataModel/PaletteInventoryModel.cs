using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Ranch;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D26 RID: 3366
	public class PaletteInventoryModel : Object
	{
		// Token: 0x06011649 RID: 71241 RVA: 0x00465004 File Offset: 0x00463204
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteInventoryModel()
		{
			Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PaletteInventoryModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr);
			PaletteInventoryModel.NativeFieldInfoPtr__ownedPalettes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, "_ownedPalettes");
			PaletteInventoryModel.NativeMethodInfoPtr_LoadFrom_Public_Void_PaletteInventoryV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, 100697493);
			PaletteInventoryModel.NativeMethodInfoPtr_SaveTo_Public_Void_PaletteInventoryV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, 100697494);
			PaletteInventoryModel.NativeMethodInfoPtr_SetOwned_Public_Boolean_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, 100697495);
			PaletteInventoryModel.NativeMethodInfoPtr_IsOwned_Public_Boolean_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, 100697496);
			PaletteInventoryModel.NativeMethodInfoPtr_IsOwned_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, 100697497);
			PaletteInventoryModel.NativeMethodInfoPtr_GetOwnedPalettes_Public_IEnumerable_1_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, 100697498);
			PaletteInventoryModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, 100697499);
		}

		// Token: 0x0601164A RID: 71242 RVA: 0x004650D4 File Offset: 0x004632D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348646, XrefRangeEnd = 348667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadFrom(PaletteInventoryV01 persistData, ILoadReferenceTranslation referenceTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistData);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(referenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.NativeMethodInfoPtr_LoadFrom_Public_Void_PaletteInventoryV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601164B RID: 71243 RVA: 0x00465128 File Offset: 0x00463328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348667, XrefRangeEnd = 348683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveTo(PaletteInventoryV01 persistData, ISaveReferenceTranslation referenceTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistData);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(referenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.NativeMethodInfoPtr_SaveTo_Public_Void_PaletteInventoryV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601164C RID: 71244 RVA: 0x0046517C File Offset: 0x0046337C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348687, RefRangeEnd = 348688, XrefRangeStart = 348683, XrefRangeEnd = 348687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetOwned(Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.NativeMethodInfoPtr_SetOwned_Public_Boolean_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601164D RID: 71245 RVA: 0x004651CC File Offset: 0x004633CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348692, RefRangeEnd = 348694, XrefRangeStart = 348688, XrefRangeEnd = 348692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOwned(Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.NativeMethodInfoPtr_IsOwned_Public_Boolean_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601164E RID: 71246 RVA: 0x0046521C File Offset: 0x0046341C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348698, RefRangeEnd = 348699, XrefRangeStart = 348694, XrefRangeEnd = 348698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOwned(string referenceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(referenceId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.NativeMethodInfoPtr_IsOwned_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601164F RID: 71247 RVA: 0x0046526C File Offset: 0x0046346C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348703, RefRangeEnd = 348705, XrefRangeStart = 348699, XrefRangeEnd = 348703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<Palette> GetOwnedPalettes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.NativeMethodInfoPtr_GetOwnedPalettes_Public_IEnumerable_1_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Palette>>(intPtr3) : null;
		}

		// Token: 0x06011650 RID: 71248 RVA: 0x004652AC File Offset: 0x004634AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348705, XrefRangeEnd = 348713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaletteInventoryModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011651 RID: 71249 RVA: 0x000950DD File Offset: 0x000932DD
		public PaletteInventoryModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059EA RID: 23018
		// (get) Token: 0x06011652 RID: 71250 RVA: 0x004652E8 File Offset: 0x004634E8
		// (set) Token: 0x06011653 RID: 71251 RVA: 0x000950E6 File Offset: 0x000932E6
		public unsafe Dictionary<string, Palette> _ownedPalettes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteInventoryModel.NativeFieldInfoPtr__ownedPalettes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Palette>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteInventoryModel.NativeFieldInfoPtr__ownedPalettes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B4BE RID: 46270
		private static readonly IntPtr NativeFieldInfoPtr__ownedPalettes;

		// Token: 0x0400B4BF RID: 46271
		private static readonly IntPtr NativeMethodInfoPtr_LoadFrom_Public_Void_PaletteInventoryV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B4C0 RID: 46272
		private static readonly IntPtr NativeMethodInfoPtr_SaveTo_Public_Void_PaletteInventoryV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B4C1 RID: 46273
		private static readonly IntPtr NativeMethodInfoPtr_SetOwned_Public_Boolean_Palette_0;

		// Token: 0x0400B4C2 RID: 46274
		private static readonly IntPtr NativeMethodInfoPtr_IsOwned_Public_Boolean_Palette_0;

		// Token: 0x0400B4C3 RID: 46275
		private static readonly IntPtr NativeMethodInfoPtr_IsOwned_Public_Boolean_String_0;

		// Token: 0x0400B4C4 RID: 46276
		private static readonly IntPtr NativeMethodInfoPtr_GetOwnedPalettes_Public_IEnumerable_1_Palette_0;

		// Token: 0x0400B4C5 RID: 46277
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001886 RID: 6278
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.PaletteInventoryModel+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Object
		{
			// Token: 0x06019BE9 RID: 105449 RVA: 0x005FC9F8 File Offset: 0x005FABF8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<PaletteInventoryModel.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PaletteInventoryModel>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteInventoryModel.__c__DisplayClass1_0>.NativeClassPtr);
				PaletteInventoryModel.__c__DisplayClass1_0.NativeFieldInfoPtr_referenceTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteInventoryModel.__c__DisplayClass1_0>.NativeClassPtr, "referenceTranslation");
				PaletteInventoryModel.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel.__c__DisplayClass1_0>.NativeClassPtr, 100697500);
				PaletteInventoryModel.__c__DisplayClass1_0.NativeMethodInfoPtr__LoadFrom_b__0_Internal_KeyValuePair_2_String_Palette_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryModel.__c__DisplayClass1_0>.NativeClassPtr, 100697501);
			}

			// Token: 0x06019BEA RID: 105450 RVA: 0x005FCA60 File Offset: 0x005FAC60
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteInventoryModel.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BEB RID: 105451 RVA: 0x005FCA9C File Offset: 0x005FAC9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348640, XrefRangeEnd = 348646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeyValuePair<string, Palette> _LoadFrom_b__0(int id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryModel.__c__DisplayClass1_0.NativeMethodInfoPtr__LoadFrom_b__0_Internal_KeyValuePair_2_String_Palette_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new KeyValuePair<string, Palette>(pointer);
			}

			// Token: 0x06019BEC RID: 105452 RVA: 0x000D7033 File Offset: 0x000D5233
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700831A RID: 33562
			// (get) Token: 0x06019BED RID: 105453 RVA: 0x005FCAE0 File Offset: 0x005FACE0
			// (set) Token: 0x06019BEE RID: 105454 RVA: 0x000D703C File Offset: 0x000D523C
			public unsafe ILoadReferenceTranslation referenceTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteInventoryModel.__c__DisplayClass1_0.NativeFieldInfoPtr_referenceTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteInventoryModel.__c__DisplayClass1_0.NativeFieldInfoPtr_referenceTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040109E8 RID: 68072
			private static readonly IntPtr NativeFieldInfoPtr_referenceTranslation;

			// Token: 0x040109E9 RID: 68073
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040109EA RID: 68074
			private static readonly IntPtr NativeMethodInfoPtr__LoadFrom_b__0_Internal_KeyValuePair_2_String_Palette_Int32_0;
		}
	}
}
