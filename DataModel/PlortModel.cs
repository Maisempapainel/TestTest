using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D2B RID: 3371
	public class PlortModel : ActorModel
	{
		// Token: 0x06011702 RID: 71426 RVA: 0x00467AB8 File Offset: 0x00465CB8
		// Note: this type is marked as 'beforefieldinit'.
		static PlortModel()
		{
			Il2CppClassPointerStore<PlortModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PlortModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortModel>.NativeClassPtr);
			PlortModel.NativeFieldInfoPtr__gameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortModel>.NativeClassPtr, "_gameObject");
			PlortModel.NativeFieldInfoPtr__invulnerability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortModel>.NativeClassPtr, "_invulnerability");
			PlortModel.NativeFieldInfoPtr__isEdibleChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortModel>.NativeClassPtr, "_isEdibleChanged");
			PlortModel.NativeMethodInfoPtr_add_IsEdibleChanged_Public_Virtual_Final_New_add_Void_IsEdibleChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortModel>.NativeClassPtr, 100697585);
			PlortModel.NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Virtual_Final_New_rem_Void_IsEdibleChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortModel>.NativeClassPtr, 100697586);
			PlortModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortModel>.NativeClassPtr, 100697587);
			PlortModel.NativeMethodInfoPtr_Init_Public_Virtual_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortModel>.NativeClassPtr, 100697588);
			PlortModel.NativeMethodInfoPtr_OnInvulnerabilityChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortModel>.NativeClassPtr, 100697589);
		}

		// Token: 0x06011703 RID: 71427 RVA: 0x00467B88 File Offset: 0x00465D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349537, XrefRangeEnd = 349546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_IsEdibleChanged(IsEdibleChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortModel.NativeMethodInfoPtr_add_IsEdibleChanged_Public_Virtual_Final_New_add_Void_IsEdibleChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011704 RID: 71428 RVA: 0x00467BCC File Offset: 0x00465DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349546, XrefRangeEnd = 349554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_IsEdibleChanged(IsEdibleChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortModel.NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Virtual_Final_New_rem_Void_IsEdibleChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011705 RID: 71429 RVA: 0x00467C10 File Offset: 0x00465E10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342973, RefRangeEnd = 342974, XrefRangeStart = 342973, XrefRangeEnd = 342974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011706 RID: 71430 RVA: 0x00467C98 File Offset: 0x00465E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349554, XrefRangeEnd = 349570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlortModel.NativeMethodInfoPtr_Init_Public_Virtual_Void_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011707 RID: 71431 RVA: 0x00467CE8 File Offset: 0x00465EE8
		[CallerCount(0)]
		public unsafe void OnInvulnerabilityChanged(bool invulnerable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref invulnerable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortModel.NativeMethodInfoPtr_OnInvulnerabilityChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011708 RID: 71432 RVA: 0x00095680 File Offset: 0x00093880
		public PlortModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A23 RID: 23075
		// (get) Token: 0x06011709 RID: 71433 RVA: 0x00467D28 File Offset: 0x00465F28
		// (set) Token: 0x0601170A RID: 71434 RVA: 0x00095689 File Offset: 0x00093889
		public unsafe GameObject _gameObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortModel.NativeFieldInfoPtr__gameObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortModel.NativeFieldInfoPtr__gameObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A24 RID: 23076
		// (get) Token: 0x0601170B RID: 71435 RVA: 0x00467D58 File Offset: 0x00465F58
		// (set) Token: 0x0601170C RID: 71436 RVA: 0x000956A8 File Offset: 0x000938A8
		public unsafe PlortInvulnerability _invulnerability
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortModel.NativeFieldInfoPtr__invulnerability);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortInvulnerability>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortModel.NativeFieldInfoPtr__invulnerability), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A25 RID: 23077
		// (get) Token: 0x0601170D RID: 71437 RVA: 0x00467D88 File Offset: 0x00465F88
		// (set) Token: 0x0601170E RID: 71438 RVA: 0x000956C7 File Offset: 0x000938C7
		public unsafe IsEdibleChangedDelegate _isEdibleChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortModel.NativeFieldInfoPtr__isEdibleChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IsEdibleChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortModel.NativeFieldInfoPtr__isEdibleChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B538 RID: 46392
		private static readonly IntPtr NativeFieldInfoPtr__gameObject;

		// Token: 0x0400B539 RID: 46393
		private static readonly IntPtr NativeFieldInfoPtr__invulnerability;

		// Token: 0x0400B53A RID: 46394
		private static readonly IntPtr NativeFieldInfoPtr__isEdibleChanged;

		// Token: 0x0400B53B RID: 46395
		private static readonly IntPtr NativeMethodInfoPtr_add_IsEdibleChanged_Public_Virtual_Final_New_add_Void_IsEdibleChangedDelegate_0;

		// Token: 0x0400B53C RID: 46396
		private static readonly IntPtr NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Virtual_Final_New_rem_Void_IsEdibleChangedDelegate_0;

		// Token: 0x0400B53D RID: 46397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B53E RID: 46398
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_GameObject_0;

		// Token: 0x0400B53F RID: 46399
		private static readonly IntPtr NativeMethodInfoPtr_OnInvulnerabilityChanged_Private_Void_Boolean_0;
	}
}
