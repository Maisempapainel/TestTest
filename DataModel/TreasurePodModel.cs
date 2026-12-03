using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D4D RID: 3405
	public class TreasurePodModel : Il2CppSystem.Object
	{
		// Token: 0x0601191C RID: 71964 RVA: 0x0046F9F4 File Offset: 0x0046DBF4
		// Note: this type is marked as 'beforefieldinit'.
		static TreasurePodModel()
		{
			Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "TreasurePodModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr);
			TreasurePodModel.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, "state");
			TreasurePodModel.NativeFieldInfoPtr_spawnQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, "spawnQueue");
			TreasurePodModel.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, "gameObj");
			TreasurePodModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, 100697928);
			TreasurePodModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, 100697929);
			TreasurePodModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, 100697930);
			TreasurePodModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, 100697931);
			TreasurePodModel.NativeMethodInfoPtr_Push_Public_Void_State_List_1_Int32_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, 100697932);
			TreasurePodModel.NativeMethodInfoPtr_Pull_Public_Void_byref_State_byref_List_1_Int32_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, 100697933);
			TreasurePodModel.NativeMethodInfoPtr_DEBUG_GetGameObject_Public_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, 100697934);
			TreasurePodModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, 100697935);
		}

		// Token: 0x0601191D RID: 71965 RVA: 0x0046FB00 File Offset: 0x0046DD00
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 47699, RefRangeEnd = 47708, XrefRangeStart = 47699, XrefRangeEnd = 47708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601191E RID: 71966 RVA: 0x0046FB44 File Offset: 0x0046DD44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 31646, RefRangeEnd = 31647, XrefRangeStart = 31646, XrefRangeEnd = 31647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601191F RID: 71967 RVA: 0x0046FB78 File Offset: 0x0046DD78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352738, RefRangeEnd = 352739, XrefRangeStart = 352727, XrefRangeEnd = 352738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011920 RID: 71968 RVA: 0x0046FBAC File Offset: 0x0046DDAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352750, RefRangeEnd = 352751, XrefRangeStart = 352739, XrefRangeEnd = 352750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011921 RID: 71969 RVA: 0x0046FBE0 File Offset: 0x0046DDE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352773, RefRangeEnd = 352774, XrefRangeStart = 352751, XrefRangeEnd = 352773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(TreasurePod.State state, List<int> spawnQueue, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawnQueue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodModel.NativeMethodInfoPtr_Push_Public_Void_State_List_1_Int32_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011922 RID: 71970 RVA: 0x0046FC44 File Offset: 0x0046DE44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352816, RefRangeEnd = 352817, XrefRangeStart = 352774, XrefRangeEnd = 352816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out TreasurePod.State state, out List<int> spawnQueue, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &state;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TreasurePodModel.NativeMethodInfoPtr_Pull_Public_Void_byref_State_byref_List_1_Int32_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			spawnQueue = ((intPtr4 == 0) ? null : new List<int>(intPtr4));
		}

		// Token: 0x06011923 RID: 71971 RVA: 0x0046FCB8 File Offset: 0x0046DEB8
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject DEBUG_GetGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodModel.NativeMethodInfoPtr_DEBUG_GetGameObject_Public_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06011924 RID: 71972 RVA: 0x0046FCF8 File Offset: 0x0046DEF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352832, RefRangeEnd = 352834, XrefRangeStart = 352817, XrefRangeEnd = 352832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreasurePodModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011925 RID: 71973 RVA: 0x0009649A File Offset: 0x0009469A
		public TreasurePodModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005AA1 RID: 23201
		// (get) Token: 0x06011926 RID: 71974 RVA: 0x0046FD34 File Offset: 0x0046DF34
		// (set) Token: 0x06011927 RID: 71975 RVA: 0x000964A3 File Offset: 0x000946A3
		public unsafe ObservableValue<TreasurePod.State> state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodModel.NativeFieldInfoPtr_state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<TreasurePod.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodModel.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AA2 RID: 23202
		// (get) Token: 0x06011928 RID: 71976 RVA: 0x0046FD64 File Offset: 0x0046DF64
		// (set) Token: 0x06011929 RID: 71977 RVA: 0x000964C2 File Offset: 0x000946C2
		public unsafe Queue<IdentifiableType> spawnQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodModel.NativeFieldInfoPtr_spawnQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodModel.NativeFieldInfoPtr_spawnQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AA3 RID: 23203
		// (get) Token: 0x0601192A RID: 71978 RVA: 0x0046FD94 File Offset: 0x0046DF94
		// (set) Token: 0x0601192B RID: 71979 RVA: 0x000964E1 File Offset: 0x000946E1
		public unsafe GameObject gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodModel.NativeFieldInfoPtr_gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodModel.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B6A3 RID: 46755
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x0400B6A4 RID: 46756
		private static readonly IntPtr NativeFieldInfoPtr_spawnQueue;

		// Token: 0x0400B6A5 RID: 46757
		private static readonly IntPtr NativeFieldInfoPtr_gameObj;

		// Token: 0x0400B6A6 RID: 46758
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B6A7 RID: 46759
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B6A8 RID: 46760
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B6A9 RID: 46761
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B6AA RID: 46762
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_State_List_1_Int32_ILoadReferenceTranslation_0;

		// Token: 0x0400B6AB RID: 46763
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_State_byref_List_1_Int32_ISaveReferenceTranslation_0;

		// Token: 0x0400B6AC RID: 46764
		private static readonly IntPtr NativeMethodInfoPtr_DEBUG_GetGameObject_Public_GameObject_0;

		// Token: 0x0400B6AD RID: 46765
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018AD RID: 6317
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019D03 RID: 105731 RVA: 0x000D7971 File Offset: 0x000D5B71
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<TreasurePodModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreasurePodModel>.NativeClassPtr, "Participant");
				TreasurePodModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_TreasurePodModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel.Participant>.NativeClassPtr, 100697936);
				TreasurePodModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_TreasurePodModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodModel.Participant>.NativeClassPtr, 100697937);
			}

			// Token: 0x06019D04 RID: 105732 RVA: 0x005FFE4C File Offset: 0x005FE04C
			[CallerCount(0)]
			public unsafe virtual void InitModel(TreasurePodModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreasurePodModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_TreasurePodModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D05 RID: 105733 RVA: 0x005FFE9C File Offset: 0x005FE09C
			[CallerCount(0)]
			public unsafe virtual void SetModel(TreasurePodModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreasurePodModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_TreasurePodModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D06 RID: 105734 RVA: 0x000D79AF File Offset: 0x000D5BAF
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A7E RID: 68222
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_TreasurePodModel_0;

			// Token: 0x04010A7F RID: 68223
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_TreasurePodModel_0;
		}
	}
}
