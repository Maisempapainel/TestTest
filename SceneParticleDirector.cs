using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000111 RID: 273
	public class SceneParticleDirector : MonoBehaviour
	{
		// Token: 0x06001868 RID: 6248 RVA: 0x0012B4DC File Offset: 0x001296DC
		// Note: this type is marked as 'beforefieldinit'.
		static SceneParticleDirector()
		{
			Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SceneParticleDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr);
			SceneParticleDirector.NativeFieldInfoPtr_waitingForSecondFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr, "waitingForSecondFrame");
			SceneParticleDirector.NativeFieldInfoPtr_hasAlreadyNotified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr, "hasAlreadyNotified");
			SceneParticleDirector.NativeMethodInfoPtr_InitForLevel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr, 100666068);
			SceneParticleDirector.NativeMethodInfoPtr_AddSecondFrameListener_Public_Void_PooledSceneParticle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr, 100666069);
			SceneParticleDirector.NativeMethodInfoPtr_NotifyOnSecondFrame_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr, 100666070);
			SceneParticleDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr, 100666071);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0012B584 File Offset: 0x00129784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60100, XrefRangeEnd = 60106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitForLevel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector.NativeMethodInfoPtr_InitForLevel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0012B5B8 File Offset: 0x001297B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 60113, RefRangeEnd = 60114, XrefRangeStart = 60106, XrefRangeEnd = 60113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSecondFrameListener(PooledSceneParticle particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(particle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector.NativeMethodInfoPtr_AddSecondFrameListener_Public_Void_PooledSceneParticle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0012B5FC File Offset: 0x001297FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60114, XrefRangeEnd = 60119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator NotifyOnSecondFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector.NativeMethodInfoPtr_NotifyOnSecondFrame_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0012B63C File Offset: 0x0012983C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60119, XrefRangeEnd = 60127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneParticleDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0000EB39 File Offset: 0x0000CD39
		public SceneParticleDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x0012B678 File Offset: 0x00129878
		// (set) Token: 0x0600186F RID: 6255 RVA: 0x0000EB42 File Offset: 0x0000CD42
		public unsafe List<PooledSceneParticle> waitingForSecondFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector.NativeFieldInfoPtr_waitingForSecondFrame);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PooledSceneParticle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector.NativeFieldInfoPtr_waitingForSecondFrame), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x0012B6A8 File Offset: 0x001298A8
		// (set) Token: 0x06001871 RID: 6257 RVA: 0x0000EB61 File Offset: 0x0000CD61
		public unsafe bool hasAlreadyNotified
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector.NativeFieldInfoPtr_hasAlreadyNotified);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector.NativeFieldInfoPtr_hasAlreadyNotified)) = value;
			}
		}

		// Token: 0x04000F74 RID: 3956
		private static readonly IntPtr NativeFieldInfoPtr_waitingForSecondFrame;

		// Token: 0x04000F75 RID: 3957
		private static readonly IntPtr NativeFieldInfoPtr_hasAlreadyNotified;

		// Token: 0x04000F76 RID: 3958
		private static readonly IntPtr NativeMethodInfoPtr_InitForLevel_Public_Void_0;

		// Token: 0x04000F77 RID: 3959
		private static readonly IntPtr NativeMethodInfoPtr_AddSecondFrameListener_Public_Void_PooledSceneParticle_0;

		// Token: 0x04000F78 RID: 3960
		private static readonly IntPtr NativeMethodInfoPtr_NotifyOnSecondFrame_Private_IEnumerator_0;

		// Token: 0x04000F79 RID: 3961
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F9B RID: 3995
		[ObfuscatedName("SceneParticleDirector+<NotifyOnSecondFrame>d__4")]
		public sealed class _NotifyOnSecondFrame_d__4 : Il2CppSystem.Object
		{
			// Token: 0x060142A0 RID: 82592 RVA: 0x004EC304 File Offset: 0x004EA504
			// Note: this type is marked as 'beforefieldinit'.
			static _NotifyOnSecondFrame_d__4()
			{
				Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneParticleDirector>.NativeClassPtr, "<NotifyOnSecondFrame>d__4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr);
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, "<>1__state");
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, "<>2__current");
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, "<>4__this");
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, 100666072);
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, 100666073);
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, 100666074);
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, 100666075);
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, 100666076);
				SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr, 100666077);
			}

			// Token: 0x060142A1 RID: 82593 RVA: 0x004EC3E4 File Offset: 0x004EA5E4
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _NotifyOnSecondFrame_d__4(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneParticleDirector._NotifyOnSecondFrame_d__4>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060142A2 RID: 82594 RVA: 0x004EC42C File Offset: 0x004EA62C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060142A3 RID: 82595 RVA: 0x004EC460 File Offset: 0x004EA660
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60089, XrefRangeEnd = 60095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17006829 RID: 26665
			// (get) Token: 0x060142A4 RID: 82596 RVA: 0x004EC49C File Offset: 0x004EA69C
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060142A5 RID: 82597 RVA: 0x004EC4DC File Offset: 0x004EA6DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60095, XrefRangeEnd = 60100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700682A RID: 26666
			// (get) Token: 0x060142A6 RID: 82598 RVA: 0x004EC510 File Offset: 0x004EA710
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060142A7 RID: 82599 RVA: 0x000AD77D File Offset: 0x000AB97D
			public _NotifyOnSecondFrame_d__4(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006826 RID: 26662
			// (get) Token: 0x060142A8 RID: 82600 RVA: 0x004EC550 File Offset: 0x004EA750
			// (set) Token: 0x060142A9 RID: 82601 RVA: 0x000AD786 File Offset: 0x000AB986
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17006827 RID: 26663
			// (get) Token: 0x060142AA RID: 82602 RVA: 0x004EC578 File Offset: 0x004EA778
			// (set) Token: 0x060142AB RID: 82603 RVA: 0x000AD7A1 File Offset: 0x000AB9A1
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006828 RID: 26664
			// (get) Token: 0x060142AC RID: 82604 RVA: 0x004EC5A8 File Offset: 0x004EA7A8
			// (set) Token: 0x060142AD RID: 82605 RVA: 0x000AD7C0 File Offset: 0x000AB9C0
			public unsafe SceneParticleDirector __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneParticleDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneParticleDirector._NotifyOnSecondFrame_d__4.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400D03F RID: 53311
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400D040 RID: 53312
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400D041 RID: 53313
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400D042 RID: 53314
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400D043 RID: 53315
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400D044 RID: 53316
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400D045 RID: 53317
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400D046 RID: 53318
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400D047 RID: 53319
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
