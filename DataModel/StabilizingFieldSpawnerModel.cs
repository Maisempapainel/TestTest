using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D47 RID: 3399
	public class StabilizingFieldSpawnerModel : Il2CppSystem.Object
	{
		// Token: 0x060118D0 RID: 71888 RVA: 0x0046E7E4 File Offset: 0x0046C9E4
		// Note: this type is marked as 'beforefieldinit'.
		static StabilizingFieldSpawnerModel()
		{
			Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "StabilizingFieldSpawnerModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr);
			StabilizingFieldSpawnerModel.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, "gameObj");
			StabilizingFieldSpawnerModel.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, "Id");
			StabilizingFieldSpawnerModel.NativeFieldInfoPtr_NextTriggerTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, "NextTriggerTime");
			StabilizingFieldSpawnerModel.NativeFieldInfoPtr_DespawnAtWorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, "DespawnAtWorldTime");
			StabilizingFieldSpawnerModel.NativeFieldInfoPtr_HasSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, "HasSpawned");
			StabilizingFieldSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, 100697881);
			StabilizingFieldSpawnerModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, 100697882);
			StabilizingFieldSpawnerModel.NativeMethodInfoPtr_HasGameObject_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, 100697883);
			StabilizingFieldSpawnerModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, 100697884);
			StabilizingFieldSpawnerModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, 100697885);
			StabilizingFieldSpawnerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, 100697886);
			StabilizingFieldSpawnerModel.NativeMethodInfoPtr_Push_Public_Void_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, 100697887);
			StabilizingFieldSpawnerModel.NativeMethodInfoPtr_Pull_Public_Void_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, 100697888);
		}

		// Token: 0x060118D1 RID: 71889 RVA: 0x0046E918 File Offset: 0x0046CB18
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 42356, RefRangeEnd = 42390, XrefRangeStart = 42356, XrefRangeEnd = 42390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StabilizingFieldSpawnerModel(string id) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118D2 RID: 71890 RVA: 0x0046E964 File Offset: 0x0046CB64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118D3 RID: 71891 RVA: 0x0046E9A8 File Offset: 0x0046CBA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352428, XrefRangeEnd = 352432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerModel.NativeMethodInfoPtr_HasGameObject_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060118D4 RID: 71892 RVA: 0x0046E9E4 File Offset: 0x0046CBE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 149512, RefRangeEnd = 149513, XrefRangeStart = 149512, XrefRangeEnd = 149513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118D5 RID: 71893 RVA: 0x0046EA18 File Offset: 0x0046CC18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352443, RefRangeEnd = 352444, XrefRangeStart = 352432, XrefRangeEnd = 352443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118D6 RID: 71894 RVA: 0x0046EA4C File Offset: 0x0046CC4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352455, RefRangeEnd = 352456, XrefRangeStart = 352444, XrefRangeEnd = 352455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118D7 RID: 71895 RVA: 0x0046EA80 File Offset: 0x0046CC80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352457, RefRangeEnd = 352458, XrefRangeStart = 352456, XrefRangeEnd = 352457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(StabilizingFieldSpawnerV01 spawnerV01)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(spawnerV01);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerModel.NativeMethodInfoPtr_Push_Public_Void_StabilizingFieldSpawnerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118D8 RID: 71896 RVA: 0x0046EAC4 File Offset: 0x0046CCC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352459, RefRangeEnd = 352460, XrefRangeStart = 352458, XrefRangeEnd = 352459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(StabilizingFieldSpawnerV01 spawnerV01)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(spawnerV01);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerModel.NativeMethodInfoPtr_Pull_Public_Void_StabilizingFieldSpawnerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118D9 RID: 71897 RVA: 0x000962E5 File Offset: 0x000944E5
		public StabilizingFieldSpawnerModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A8E RID: 23182
		// (get) Token: 0x060118DA RID: 71898 RVA: 0x0046EB08 File Offset: 0x0046CD08
		// (set) Token: 0x060118DB RID: 71899 RVA: 0x000962EE File Offset: 0x000944EE
		public unsafe GameObject gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A8F RID: 23183
		// (get) Token: 0x060118DC RID: 71900 RVA: 0x0046EB38 File Offset: 0x0046CD38
		// (set) Token: 0x060118DD RID: 71901 RVA: 0x0009630D File Offset: 0x0009450D
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005A90 RID: 23184
		// (get) Token: 0x060118DE RID: 71902 RVA: 0x0046EB60 File Offset: 0x0046CD60
		// (set) Token: 0x060118DF RID: 71903 RVA: 0x0009632C File Offset: 0x0009452C
		public unsafe double NextTriggerTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_NextTriggerTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_NextTriggerTime)) = value;
			}
		}

		// Token: 0x17005A91 RID: 23185
		// (get) Token: 0x060118E0 RID: 71904 RVA: 0x0046EB88 File Offset: 0x0046CD88
		// (set) Token: 0x060118E1 RID: 71905 RVA: 0x00096347 File Offset: 0x00094547
		public unsafe double DespawnAtWorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_DespawnAtWorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_DespawnAtWorldTime)) = value;
			}
		}

		// Token: 0x17005A92 RID: 23186
		// (get) Token: 0x060118E2 RID: 71906 RVA: 0x0046EBB0 File Offset: 0x0046CDB0
		// (set) Token: 0x060118E3 RID: 71907 RVA: 0x00096362 File Offset: 0x00094562
		public unsafe bool HasSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_HasSpawned);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerModel.NativeFieldInfoPtr_HasSpawned)) = value;
			}
		}

		// Token: 0x0400B670 RID: 46704
		private static readonly IntPtr NativeFieldInfoPtr_gameObj;

		// Token: 0x0400B671 RID: 46705
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x0400B672 RID: 46706
		private static readonly IntPtr NativeFieldInfoPtr_NextTriggerTime;

		// Token: 0x0400B673 RID: 46707
		private static readonly IntPtr NativeFieldInfoPtr_DespawnAtWorldTime;

		// Token: 0x0400B674 RID: 46708
		private static readonly IntPtr NativeFieldInfoPtr_HasSpawned;

		// Token: 0x0400B675 RID: 46709
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400B676 RID: 46710
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B677 RID: 46711
		private static readonly IntPtr NativeMethodInfoPtr_HasGameObject_Public_Boolean_0;

		// Token: 0x0400B678 RID: 46712
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B679 RID: 46713
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B67A RID: 46714
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B67B RID: 46715
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_StabilizingFieldSpawnerV01_0;

		// Token: 0x0400B67C RID: 46716
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_StabilizingFieldSpawnerV01_0;

		// Token: 0x020018A9 RID: 6313
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019CEB RID: 105707 RVA: 0x000D7883 File Offset: 0x000D5A83
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<StabilizingFieldSpawnerModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StabilizingFieldSpawnerModel>.NativeClassPtr, "Participant");
				StabilizingFieldSpawnerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_StabilizingFieldSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel.Participant>.NativeClassPtr, 100697889);
				StabilizingFieldSpawnerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_StabilizingFieldSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerModel.Participant>.NativeClassPtr, 100697890);
			}

			// Token: 0x06019CEC RID: 105708 RVA: 0x005FFA34 File Offset: 0x005FDC34
			[CallerCount(0)]
			public unsafe virtual void InitModel(StabilizingFieldSpawnerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StabilizingFieldSpawnerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_StabilizingFieldSpawnerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CED RID: 105709 RVA: 0x005FFA84 File Offset: 0x005FDC84
			[CallerCount(0)]
			public unsafe virtual void SetModel(StabilizingFieldSpawnerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StabilizingFieldSpawnerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_StabilizingFieldSpawnerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CEE RID: 105710 RVA: 0x000D78C1 File Offset: 0x000D5AC1
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A72 RID: 68210
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_StabilizingFieldSpawnerModel_0;

			// Token: 0x04010A73 RID: 68211
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_StabilizingFieldSpawnerModel_0;
		}
	}
}
