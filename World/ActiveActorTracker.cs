using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000429 RID: 1065
	public class ActiveActorTracker : MonoBehaviour
	{
		// Token: 0x06005BCE RID: 23502 RVA: 0x0020370C File Offset: 0x0020190C
		// Note: this type is marked as 'beforefieldinit'.
		static ActiveActorTracker()
		{
			Il2CppClassPointerStore<ActiveActorTracker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "ActiveActorTracker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActiveActorTracker>.NativeClassPtr);
			ActiveActorTracker.NativeFieldInfoPtr__actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActiveActorTracker>.NativeClassPtr, "_actors");
			ActiveActorTracker.NativeMethodInfoPtr_GetActiveActors_Public_ReadOnlyCollection_1_IdentifiableActor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveActorTracker>.NativeClassPtr, 100675317);
			ActiveActorTracker.NativeMethodInfoPtr_Register_Public_Void_IdentifiableActor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveActorTracker>.NativeClassPtr, 100675318);
			ActiveActorTracker.NativeMethodInfoPtr_Deregister_Public_Void_IdentifiableActor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveActorTracker>.NativeClassPtr, 100675319);
			ActiveActorTracker.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveActorTracker>.NativeClassPtr, 100675320);
		}

		// Token: 0x06005BCF RID: 23503 RVA: 0x002037A0 File Offset: 0x002019A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138135, RefRangeEnd = 138136, XrefRangeStart = 138129, XrefRangeEnd = 138135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadOnlyCollection<IdentifiableActor> GetActiveActors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveActorTracker.NativeMethodInfoPtr_GetActiveActors_Public_ReadOnlyCollection_1_IdentifiableActor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<IdentifiableActor>>(intPtr3) : null;
		}

		// Token: 0x06005BD0 RID: 23504 RVA: 0x002037E0 File Offset: 0x002019E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138142, RefRangeEnd = 138143, XrefRangeStart = 138136, XrefRangeEnd = 138142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Register(IdentifiableActor actor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveActorTracker.NativeMethodInfoPtr_Register_Public_Void_IdentifiableActor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BD1 RID: 23505 RVA: 0x00203824 File Offset: 0x00201A24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138149, RefRangeEnd = 138150, XrefRangeStart = 138143, XrefRangeEnd = 138149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Deregister(IdentifiableActor actor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveActorTracker.NativeMethodInfoPtr_Deregister_Public_Void_IdentifiableActor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BD2 RID: 23506 RVA: 0x00203868 File Offset: 0x00201A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138150, XrefRangeEnd = 138158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActiveActorTracker() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActiveActorTracker>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveActorTracker.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BD3 RID: 23507 RVA: 0x00031CBA File Offset: 0x0002FEBA
		public ActiveActorTracker(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001D5E RID: 7518
		// (get) Token: 0x06005BD4 RID: 23508 RVA: 0x002038A4 File Offset: 0x00201AA4
		// (set) Token: 0x06005BD5 RID: 23509 RVA: 0x00031CC3 File Offset: 0x0002FEC3
		public unsafe List<IdentifiableActor> _actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveActorTracker.NativeFieldInfoPtr__actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableActor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveActorTracker.NativeFieldInfoPtr__actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003C3A RID: 15418
		private static readonly IntPtr NativeFieldInfoPtr__actors;

		// Token: 0x04003C3B RID: 15419
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveActors_Public_ReadOnlyCollection_1_IdentifiableActor_0;

		// Token: 0x04003C3C RID: 15420
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Void_IdentifiableActor_0;

		// Token: 0x04003C3D RID: 15421
		private static readonly IntPtr NativeMethodInfoPtr_Deregister_Public_Void_IdentifiableActor_0;

		// Token: 0x04003C3E RID: 15422
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
