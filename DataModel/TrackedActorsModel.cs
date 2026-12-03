using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D4C RID: 3404
	public class TrackedActorsModel : Il2CppSystem.Object
	{
		// Token: 0x06011912 RID: 71954 RVA: 0x0046F770 File Offset: 0x0046D970
		// Note: this type is marked as 'beforefieldinit'.
		static TrackedActorsModel()
		{
			Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "TrackedActorsModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr);
			TrackedActorsModel.NativeFieldInfoPtr_trackedActorIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr, "trackedActorIds");
			TrackedActorsModel.NativeMethodInfoPtr_AddActor_Public_Void_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr, 100697921);
			TrackedActorsModel.NativeMethodInfoPtr_RemoveActor_Public_Void_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr, 100697922);
			TrackedActorsModel.NativeMethodInfoPtr_SetParticipant_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr, 100697923);
			TrackedActorsModel.NativeMethodInfoPtr_Push_Public_Void_HashSet_1_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr, 100697924);
			TrackedActorsModel.NativeMethodInfoPtr_Pull_Public_Void_byref_HashSet_1_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr, 100697925);
			TrackedActorsModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr, 100697926);
		}

		// Token: 0x06011913 RID: 71955 RVA: 0x0046F82C File Offset: 0x0046DA2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352697, RefRangeEnd = 352698, XrefRangeStart = 352693, XrefRangeEnd = 352697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddActor(ActorId actor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsModel.NativeMethodInfoPtr_AddActor_Public_Void_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011914 RID: 71956 RVA: 0x0046F86C File Offset: 0x0046DA6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352702, RefRangeEnd = 352703, XrefRangeStart = 352698, XrefRangeEnd = 352702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveActor(ActorId actor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsModel.NativeMethodInfoPtr_RemoveActor_Public_Void_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011915 RID: 71957 RVA: 0x0046F8AC File Offset: 0x0046DAAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352714, RefRangeEnd = 352715, XrefRangeStart = 352703, XrefRangeEnd = 352714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsModel.NativeMethodInfoPtr_SetParticipant_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011916 RID: 71958 RVA: 0x0046F8F0 File Offset: 0x0046DAF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(HashSet<ActorId> trackedActorIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(trackedActorIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsModel.NativeMethodInfoPtr_Push_Public_Void_HashSet_1_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011917 RID: 71959 RVA: 0x0046F934 File Offset: 0x0046DB34
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 342593, RefRangeEnd = 342602, XrefRangeStart = 342593, XrefRangeEnd = 342602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out HashSet<ActorId> trackedActorIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TrackedActorsModel.NativeMethodInfoPtr_Pull_Public_Void_byref_HashSet_1_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			trackedActorIds = ((intPtr4 == 0) ? null : new HashSet<ActorId>(intPtr4));
		}

		// Token: 0x06011918 RID: 71960 RVA: 0x0046F988 File Offset: 0x0046DB88
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 352723, RefRangeEnd = 352727, XrefRangeStart = 352715, XrefRangeEnd = 352723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackedActorsModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011919 RID: 71961 RVA: 0x00096472 File Offset: 0x00094672
		public TrackedActorsModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005AA0 RID: 23200
		// (get) Token: 0x0601191A RID: 71962 RVA: 0x0046F9C4 File Offset: 0x0046DBC4
		// (set) Token: 0x0601191B RID: 71963 RVA: 0x0009647B File Offset: 0x0009467B
		public unsafe HashSet<ActorId> trackedActorIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackedActorsModel.NativeFieldInfoPtr_trackedActorIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ActorId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackedActorsModel.NativeFieldInfoPtr_trackedActorIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B69C RID: 46748
		private static readonly IntPtr NativeFieldInfoPtr_trackedActorIds;

		// Token: 0x0400B69D RID: 46749
		private static readonly IntPtr NativeMethodInfoPtr_AddActor_Public_Void_ActorId_0;

		// Token: 0x0400B69E RID: 46750
		private static readonly IntPtr NativeMethodInfoPtr_RemoveActor_Public_Void_ActorId_0;

		// Token: 0x0400B69F RID: 46751
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_GameObject_0;

		// Token: 0x0400B6A0 RID: 46752
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_HashSet_1_ActorId_0;

		// Token: 0x0400B6A1 RID: 46753
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_HashSet_1_ActorId_0;

		// Token: 0x0400B6A2 RID: 46754
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018AC RID: 6316
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019D00 RID: 105728 RVA: 0x000D793E File Offset: 0x000D5B3E
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<TrackedActorsModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TrackedActorsModel>.NativeClassPtr, "Participant");
				TrackedActorsModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_TrackedActorsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsModel.Participant>.NativeClassPtr, 100697927);
			}

			// Token: 0x06019D01 RID: 105729 RVA: 0x005FFDFC File Offset: 0x005FDFFC
			[CallerCount(0)]
			public unsafe virtual void SetModel(TrackedActorsModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackedActorsModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_TrackedActorsModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D02 RID: 105730 RVA: 0x000D7968 File Offset: 0x000D5B68
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A7D RID: 68221
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_TrackedActorsModel_0;
		}
	}
}
