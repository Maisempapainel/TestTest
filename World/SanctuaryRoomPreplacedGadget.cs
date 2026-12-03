using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000444 RID: 1092
	public class SanctuaryRoomPreplacedGadget : SRBehaviour
	{
		// Token: 0x06005ECD RID: 24269 RVA: 0x0020BB78 File Offset: 0x00209D78
		// Note: this type is marked as 'beforefieldinit'.
		static SanctuaryRoomPreplacedGadget()
		{
			Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "SanctuaryRoomPreplacedGadget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr);
			SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr, "_id");
			SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__gadgetDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr, "_gadgetDefinition");
			SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__gadgetModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr, "_gadgetModel");
			SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr_EnsureGadgetIsInstantiated_Public_Void_GameModel_SanctuaryRoomModel_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr, 100675538);
			SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr_OnGadgetGameModelSet_Public_Virtual_Final_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr, 100675539);
			SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr_DestroyGadget_Public_Void_GameModel_SanctuaryRoomModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr, 100675540);
			SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr, 100675541);
			SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr, 100675542);
		}

		// Token: 0x06005ECE RID: 24270 RVA: 0x0020BC48 File Offset: 0x00209E48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141087, RefRangeEnd = 141088, XrefRangeStart = 141060, XrefRangeEnd = 141087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureGadgetIsInstantiated(GameModel gameModel, SanctuaryRoomModel roomModel, SceneGroup sceneGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(roomModel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr_EnsureGadgetIsInstantiated_Public_Void_GameModel_SanctuaryRoomModel_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005ECF RID: 24271 RVA: 0x0020BCB0 File Offset: 0x00209EB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141088, XrefRangeEnd = 141099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnGadgetGameModelSet(GameObject gadgetGameObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetGameObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr_OnGadgetGameModelSet_Public_Virtual_Final_New_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005ED0 RID: 24272 RVA: 0x0020BCF4 File Offset: 0x00209EF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141109, RefRangeEnd = 141110, XrefRangeStart = 141099, XrefRangeEnd = 141109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyGadget(GameModel gameModel, SanctuaryRoomModel roomModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(roomModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr_DestroyGadget_Public_Void_GameModel_SanctuaryRoomModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005ED1 RID: 24273 RVA: 0x0020BD48 File Offset: 0x00209F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141110, XrefRangeEnd = 141111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005ED2 RID: 24274 RVA: 0x0020BD7C File Offset: 0x00209F7C
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SanctuaryRoomPreplacedGadget() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005ED3 RID: 24275 RVA: 0x000339E1 File Offset: 0x00031BE1
		public SanctuaryRoomPreplacedGadget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E6D RID: 7789
		// (get) Token: 0x06005ED4 RID: 24276 RVA: 0x0020BDB8 File Offset: 0x00209FB8
		// (set) Token: 0x06005ED5 RID: 24277 RVA: 0x000339EA File Offset: 0x00031BEA
		public SanctuaryRoomPreplacedGadgetId _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__id);
				return new SanctuaryRoomPreplacedGadgetId(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__id), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001E6E RID: 7790
		// (get) Token: 0x06005ED6 RID: 24278 RVA: 0x0020BDE8 File Offset: 0x00209FE8
		// (set) Token: 0x06005ED7 RID: 24279 RVA: 0x00033A18 File Offset: 0x00031C18
		public unsafe GadgetDefinition _gadgetDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__gadgetDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__gadgetDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E6F RID: 7791
		// (get) Token: 0x06005ED8 RID: 24280 RVA: 0x0020BE18 File Offset: 0x0020A018
		// (set) Token: 0x06005ED9 RID: 24281 RVA: 0x00033A37 File Offset: 0x00031C37
		public unsafe GadgetModel _gadgetModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__gadgetModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomPreplacedGadget.NativeFieldInfoPtr__gadgetModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003DFB RID: 15867
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x04003DFC RID: 15868
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDefinition;

		// Token: 0x04003DFD RID: 15869
		private static readonly IntPtr NativeFieldInfoPtr__gadgetModel;

		// Token: 0x04003DFE RID: 15870
		private static readonly IntPtr NativeMethodInfoPtr_EnsureGadgetIsInstantiated_Public_Void_GameModel_SanctuaryRoomModel_SceneGroup_0;

		// Token: 0x04003DFF RID: 15871
		private static readonly IntPtr NativeMethodInfoPtr_OnGadgetGameModelSet_Public_Virtual_Final_New_Void_GameObject_0;

		// Token: 0x04003E00 RID: 15872
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGadget_Public_Void_GameModel_SanctuaryRoomModel_0;

		// Token: 0x04003E01 RID: 15873
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003E02 RID: 15874
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
