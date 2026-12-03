using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D46 RID: 3398
	public class SprinkleCanisterModel : Il2CppSystem.Object
	{
		// Token: 0x060118BC RID: 71868 RVA: 0x0046E404 File Offset: 0x0046C604
		// Note: this type is marked as 'beforefieldinit'.
		static SprinkleCanisterModel()
		{
			Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "SprinkleCanisterModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr);
			SprinkleCanisterModel.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, "Id");
			SprinkleCanisterModel.NativeFieldInfoPtr__gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, "_gameObj");
			SprinkleCanisterModel.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, "Ammo");
			SprinkleCanisterModel.NativeFieldInfoPtr_LastUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, "LastUpdateTime");
			SprinkleCanisterModel.NativeFieldInfoPtr_CurrentRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, "CurrentRate");
			SprinkleCanisterModel.NativeFieldInfoPtr_AccumulatedSprinkles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, "AccumulatedSprinkles");
			SprinkleCanisterModel.NativeMethodInfoPtr__ctor_Public_Void_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, 100697873);
			SprinkleCanisterModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, 100697874);
			SprinkleCanisterModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, 100697875);
			SprinkleCanisterModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, 100697876);
			SprinkleCanisterModel.NativeMethodInfoPtr_Push_Public_Void_SprinkleCanisterV01_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, 100697877);
			SprinkleCanisterModel.NativeMethodInfoPtr_Pull_Public_Void_SprinkleCanisterV01_byref_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, 100697878);
		}

		// Token: 0x060118BD RID: 71869 RVA: 0x0046E524 File Offset: 0x0046C724
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352394, RefRangeEnd = 352396, XrefRangeStart = 352387, XrefRangeEnd = 352394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SprinkleCanisterModel(string id, double lastUpdatedTime = 0.0) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastUpdatedTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterModel.NativeMethodInfoPtr__ctor_Public_Void_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118BE RID: 71870 RVA: 0x0046E580 File Offset: 0x0046C780
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118BF RID: 71871 RVA: 0x0046E5C4 File Offset: 0x0046C7C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352407, RefRangeEnd = 352408, XrefRangeStart = 352396, XrefRangeEnd = 352407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118C0 RID: 71872 RVA: 0x0046E5F8 File Offset: 0x0046C7F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352419, RefRangeEnd = 352420, XrefRangeStart = 352408, XrefRangeEnd = 352419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118C1 RID: 71873 RVA: 0x0046E62C File Offset: 0x0046C82C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352423, RefRangeEnd = 352424, XrefRangeStart = 352420, XrefRangeEnd = 352423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(SprinkleCanisterV01 sprinkleCanisterData, Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprinkleCanisterData);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(slots);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterModel.NativeMethodInfoPtr_Push_Public_Void_SprinkleCanisterV01_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118C2 RID: 71874 RVA: 0x0046E680 File Offset: 0x0046C880
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352427, RefRangeEnd = 352428, XrefRangeStart = 352424, XrefRangeEnd = 352427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(SprinkleCanisterV01 spawnerV01, out Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(spawnerV01);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterModel.NativeMethodInfoPtr_Pull_Public_Void_SprinkleCanisterV01_byref_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			slots = ((intPtr4 == 0) ? null : new Il2CppReferenceArray<AmmoSlot>(intPtr4));
		}

		// Token: 0x060118C3 RID: 71875 RVA: 0x0009622E File Offset: 0x0009442E
		public SprinkleCanisterModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A88 RID: 23176
		// (get) Token: 0x060118C4 RID: 71876 RVA: 0x0046E6E4 File Offset: 0x0046C8E4
		// (set) Token: 0x060118C5 RID: 71877 RVA: 0x00096237 File Offset: 0x00094437
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005A89 RID: 23177
		// (get) Token: 0x060118C6 RID: 71878 RVA: 0x0046E70C File Offset: 0x0046C90C
		// (set) Token: 0x060118C7 RID: 71879 RVA: 0x00096256 File Offset: 0x00094456
		public unsafe GameObject _gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr__gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr__gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A8A RID: 23178
		// (get) Token: 0x060118C8 RID: 71880 RVA: 0x0046E73C File Offset: 0x0046C93C
		// (set) Token: 0x060118C9 RID: 71881 RVA: 0x00096275 File Offset: 0x00094475
		public unsafe AmmoModel Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A8B RID: 23179
		// (get) Token: 0x060118CA RID: 71882 RVA: 0x0046E76C File Offset: 0x0046C96C
		// (set) Token: 0x060118CB RID: 71883 RVA: 0x00096294 File Offset: 0x00094494
		public unsafe double LastUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_LastUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_LastUpdateTime)) = value;
			}
		}

		// Token: 0x17005A8C RID: 23180
		// (get) Token: 0x060118CC RID: 71884 RVA: 0x0046E794 File Offset: 0x0046C994
		// (set) Token: 0x060118CD RID: 71885 RVA: 0x000962AF File Offset: 0x000944AF
		public unsafe double CurrentRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_CurrentRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_CurrentRate)) = value;
			}
		}

		// Token: 0x17005A8D RID: 23181
		// (get) Token: 0x060118CE RID: 71886 RVA: 0x0046E7BC File Offset: 0x0046C9BC
		// (set) Token: 0x060118CF RID: 71887 RVA: 0x000962CA File Offset: 0x000944CA
		public unsafe double AccumulatedSprinkles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_AccumulatedSprinkles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterModel.NativeFieldInfoPtr_AccumulatedSprinkles)) = value;
			}
		}

		// Token: 0x0400B664 RID: 46692
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x0400B665 RID: 46693
		private static readonly IntPtr NativeFieldInfoPtr__gameObj;

		// Token: 0x0400B666 RID: 46694
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400B667 RID: 46695
		private static readonly IntPtr NativeFieldInfoPtr_LastUpdateTime;

		// Token: 0x0400B668 RID: 46696
		private static readonly IntPtr NativeFieldInfoPtr_CurrentRate;

		// Token: 0x0400B669 RID: 46697
		private static readonly IntPtr NativeFieldInfoPtr_AccumulatedSprinkles;

		// Token: 0x0400B66A RID: 46698
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Double_0;

		// Token: 0x0400B66B RID: 46699
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B66C RID: 46700
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B66D RID: 46701
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B66E RID: 46702
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_SprinkleCanisterV01_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B66F RID: 46703
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_SprinkleCanisterV01_byref_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x020018A8 RID: 6312
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019CE7 RID: 105703 RVA: 0x000D783C File Offset: 0x000D5A3C
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<SprinkleCanisterModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SprinkleCanisterModel>.NativeClassPtr, "Participant");
				SprinkleCanisterModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SprinkleCanisterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterModel.Participant>.NativeClassPtr, 100697879);
				SprinkleCanisterModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SprinkleCanisterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterModel.Participant>.NativeClassPtr, 100697880);
			}

			// Token: 0x06019CE8 RID: 105704 RVA: 0x005FF994 File Offset: 0x005FDB94
			[CallerCount(0)]
			public unsafe virtual void InitModel(SprinkleCanisterModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SprinkleCanisterModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SprinkleCanisterModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CE9 RID: 105705 RVA: 0x005FF9E4 File Offset: 0x005FDBE4
			[CallerCount(0)]
			public unsafe virtual void SetModel(SprinkleCanisterModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SprinkleCanisterModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SprinkleCanisterModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CEA RID: 105706 RVA: 0x000D787A File Offset: 0x000D5A7A
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A70 RID: 68208
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SprinkleCanisterModel_0;

			// Token: 0x04010A71 RID: 68209
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SprinkleCanisterModel_0;
		}
	}
}
