using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.UI.Themes;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D39 RID: 3385
	public class SanctuaryRoomModel : Object
	{
		// Token: 0x060117EE RID: 71662 RVA: 0x0046B4DC File Offset: 0x004696DC
		// Note: this type is marked as 'beforefieldinit'.
		static SanctuaryRoomModel()
		{
			Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "SanctuaryRoomModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr);
			SanctuaryRoomModel.NativeFieldInfoPtr__theme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, "_theme");
			SanctuaryRoomModel.NativeFieldInfoPtr__preplacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, "_preplacedGadgets");
			SanctuaryRoomModel.NativeMethodInfoPtr_GetTheme_Public_ThemeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, 100697752);
			SanctuaryRoomModel.NativeMethodInfoPtr_SetTheme_Public_Void_ThemeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, 100697753);
			SanctuaryRoomModel.NativeMethodInfoPtr_Push_Public_Void_SanctuaryRoomV02_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, 100697754);
			SanctuaryRoomModel.NativeMethodInfoPtr_Pull_Public_Void_SanctuaryRoomV02_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, 100697755);
			SanctuaryRoomModel.NativeMethodInfoPtr_SetPreplacedGadget_Public_Void_SanctuaryRoomPreplacedGadgetId_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, 100697756);
			SanctuaryRoomModel.NativeMethodInfoPtr_TryGetPreplacedGadget_Public_Boolean_SanctuaryRoomPreplacedGadgetId_byref_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, 100697757);
			SanctuaryRoomModel.NativeMethodInfoPtr_ClearPreplacedGadget_Public_Void_SanctuaryRoomPreplacedGadgetId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, 100697758);
			SanctuaryRoomModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, 100697759);
		}

		// Token: 0x060117EF RID: 71663 RVA: 0x0046B5D4 File Offset: 0x004697D4
		[CallerCount(60)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThemeDefinition GetTheme()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomModel.NativeMethodInfoPtr_GetTheme_Public_ThemeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ThemeDefinition>(intPtr3) : null;
		}

		// Token: 0x060117F0 RID: 71664 RVA: 0x0046B614 File Offset: 0x00469814
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTheme(ThemeDefinition value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomModel.NativeMethodInfoPtr_SetTheme_Public_Void_ThemeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117F1 RID: 71665 RVA: 0x0046B658 File Offset: 0x00469858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351209, RefRangeEnd = 351210, XrefRangeStart = 351181, XrefRangeEnd = 351209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(SanctuaryRoomV02 data, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomModel.NativeMethodInfoPtr_Push_Public_Void_SanctuaryRoomV02_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117F2 RID: 71666 RVA: 0x0046B6AC File Offset: 0x004698AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351233, RefRangeEnd = 351234, XrefRangeStart = 351210, XrefRangeEnd = 351233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(SanctuaryRoomV02 data, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomModel.NativeMethodInfoPtr_Pull_Public_Void_SanctuaryRoomV02_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117F3 RID: 71667 RVA: 0x0046B700 File Offset: 0x00469900
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351238, RefRangeEnd = 351239, XrefRangeStart = 351234, XrefRangeEnd = 351238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPreplacedGadget(SanctuaryRoomPreplacedGadgetId id, ActorId gadgetActorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(id));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetActorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomModel.NativeMethodInfoPtr_SetPreplacedGadget_Public_Void_SanctuaryRoomPreplacedGadgetId_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117F4 RID: 71668 RVA: 0x0046B758 File Offset: 0x00469958
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351243, RefRangeEnd = 351244, XrefRangeStart = 351239, XrefRangeEnd = 351243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetPreplacedGadget(SanctuaryRoomPreplacedGadgetId id, out ActorId actorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(id));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &actorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomModel.NativeMethodInfoPtr_TryGetPreplacedGadget_Public_Boolean_SanctuaryRoomPreplacedGadgetId_byref_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060117F5 RID: 71669 RVA: 0x0046B7B8 File Offset: 0x004699B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351248, RefRangeEnd = 351249, XrefRangeStart = 351244, XrefRangeEnd = 351248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearPreplacedGadget(SanctuaryRoomPreplacedGadgetId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(id));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomModel.NativeMethodInfoPtr_ClearPreplacedGadget_Public_Void_SanctuaryRoomPreplacedGadgetId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117F6 RID: 71670 RVA: 0x0046B800 File Offset: 0x00469A00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 351257, RefRangeEnd = 351259, XrefRangeStart = 351249, XrefRangeEnd = 351257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SanctuaryRoomModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117F7 RID: 71671 RVA: 0x00095C52 File Offset: 0x00093E52
		public SanctuaryRoomModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A55 RID: 23125
		// (get) Token: 0x060117F8 RID: 71672 RVA: 0x0046B83C File Offset: 0x00469A3C
		// (set) Token: 0x060117F9 RID: 71673 RVA: 0x00095C5B File Offset: 0x00093E5B
		public unsafe ThemeDefinition _theme
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomModel.NativeFieldInfoPtr__theme);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThemeDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomModel.NativeFieldInfoPtr__theme), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A56 RID: 23126
		// (get) Token: 0x060117FA RID: 71674 RVA: 0x0046B86C File Offset: 0x00469A6C
		// (set) Token: 0x060117FB RID: 71675 RVA: 0x00095C7A File Offset: 0x00093E7A
		public unsafe Dictionary<SanctuaryRoomPreplacedGadgetId, ActorId> _preplacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomModel.NativeFieldInfoPtr__preplacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<SanctuaryRoomPreplacedGadgetId, ActorId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomModel.NativeFieldInfoPtr__preplacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B5DD RID: 46557
		private static readonly IntPtr NativeFieldInfoPtr__theme;

		// Token: 0x0400B5DE RID: 46558
		private static readonly IntPtr NativeFieldInfoPtr__preplacedGadgets;

		// Token: 0x0400B5DF RID: 46559
		private static readonly IntPtr NativeMethodInfoPtr_GetTheme_Public_ThemeDefinition_0;

		// Token: 0x0400B5E0 RID: 46560
		private static readonly IntPtr NativeMethodInfoPtr_SetTheme_Public_Void_ThemeDefinition_0;

		// Token: 0x0400B5E1 RID: 46561
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_SanctuaryRoomV02_ILoadReferenceTranslation_0;

		// Token: 0x0400B5E2 RID: 46562
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_SanctuaryRoomV02_ISaveReferenceTranslation_0;

		// Token: 0x0400B5E3 RID: 46563
		private static readonly IntPtr NativeMethodInfoPtr_SetPreplacedGadget_Public_Void_SanctuaryRoomPreplacedGadgetId_ActorId_0;

		// Token: 0x0400B5E4 RID: 46564
		private static readonly IntPtr NativeMethodInfoPtr_TryGetPreplacedGadget_Public_Boolean_SanctuaryRoomPreplacedGadgetId_byref_ActorId_0;

		// Token: 0x0400B5E5 RID: 46565
		private static readonly IntPtr NativeMethodInfoPtr_ClearPreplacedGadget_Public_Void_SanctuaryRoomPreplacedGadgetId_0;

		// Token: 0x0400B5E6 RID: 46566
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200189D RID: 6301
		public class IParticipant : Il2CppObjectBase
		{
			// Token: 0x06019C9D RID: 105629 RVA: 0x000D75B4 File Offset: 0x000D57B4
			// Note: this type is marked as 'beforefieldinit'.
			static IParticipant()
			{
				Il2CppClassPointerStore<SanctuaryRoomModel.IParticipant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SanctuaryRoomModel>.NativeClassPtr, "IParticipant");
				SanctuaryRoomModel.IParticipant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SanctuaryRoomModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel.IParticipant>.NativeClassPtr, 100697760);
				SanctuaryRoomModel.IParticipant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SanctuaryRoomModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomModel.IParticipant>.NativeClassPtr, 100697761);
			}

			// Token: 0x06019C9E RID: 105630 RVA: 0x005FEC44 File Offset: 0x005FCE44
			[CallerCount(0)]
			public unsafe virtual void InitModel(SanctuaryRoomModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomModel.IParticipant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SanctuaryRoomModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C9F RID: 105631 RVA: 0x005FEC94 File Offset: 0x005FCE94
			[CallerCount(0)]
			public unsafe virtual void SetModel(SanctuaryRoomModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomModel.IParticipant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SanctuaryRoomModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CA0 RID: 105632 RVA: 0x000D75F2 File Offset: 0x000D57F2
			public IParticipant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A49 RID: 68169
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SanctuaryRoomModel_0;

			// Token: 0x04010A4A RID: 68170
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SanctuaryRoomModel_0;
		}
	}
}
