using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000428 RID: 1064
	public class ActivateWithQuery : MonoBehaviour
	{
		// Token: 0x06005BC6 RID: 23494 RVA: 0x00203564 File Offset: 0x00201764
		// Note: this type is marked as 'beforefieldinit'.
		static ActivateWithQuery()
		{
			Il2CppClassPointerStore<ActivateWithQuery>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "ActivateWithQuery");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActivateWithQuery>.NativeClassPtr);
			ActivateWithQuery.NativeFieldInfoPtr__query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActivateWithQuery>.NativeClassPtr, "_query");
			ActivateWithQuery.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivateWithQuery>.NativeClassPtr, 100675313);
			ActivateWithQuery.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivateWithQuery>.NativeClassPtr, 100675314);
			ActivateWithQuery.NativeMethodInfoPtr_OnSatisfiedChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivateWithQuery>.NativeClassPtr, 100675315);
			ActivateWithQuery.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivateWithQuery>.NativeClassPtr, 100675316);
		}

		// Token: 0x06005BC7 RID: 23495 RVA: 0x002035F8 File Offset: 0x002017F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138110, XrefRangeEnd = 138120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivateWithQuery.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BC8 RID: 23496 RVA: 0x0020362C File Offset: 0x0020182C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138120, XrefRangeEnd = 138129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivateWithQuery.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BC9 RID: 23497 RVA: 0x00203660 File Offset: 0x00201860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 53686, RefRangeEnd = 53687, XrefRangeStart = 53686, XrefRangeEnd = 53687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSatisfiedChanged(bool satisfied)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref satisfied;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivateWithQuery.NativeMethodInfoPtr_OnSatisfiedChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BCA RID: 23498 RVA: 0x002036A0 File Offset: 0x002018A0
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActivateWithQuery() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActivateWithQuery>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivateWithQuery.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BCB RID: 23499 RVA: 0x00031C92 File Offset: 0x0002FE92
		public ActivateWithQuery(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001D5D RID: 7517
		// (get) Token: 0x06005BCC RID: 23500 RVA: 0x002036DC File Offset: 0x002018DC
		// (set) Token: 0x06005BCD RID: 23501 RVA: 0x00031C9B File Offset: 0x0002FE9B
		public unsafe Query _query
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActivateWithQuery.NativeFieldInfoPtr__query);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Query>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActivateWithQuery.NativeFieldInfoPtr__query), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003C35 RID: 15413
		private static readonly IntPtr NativeFieldInfoPtr__query;

		// Token: 0x04003C36 RID: 15414
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003C37 RID: 15415
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003C38 RID: 15416
		private static readonly IntPtr NativeMethodInfoPtr_OnSatisfiedChanged_Private_Void_Boolean_0;

		// Token: 0x04003C39 RID: 15417
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
