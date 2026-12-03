using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200044F RID: 1103
	public class VacBudOnStalk : MonoBehaviour
	{
		// Token: 0x06005FAF RID: 24495 RVA: 0x0020E5A0 File Offset: 0x0020C7A0
		// Note: this type is marked as 'beforefieldinit'.
		static VacBudOnStalk()
		{
			Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "VacBudOnStalk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr);
			VacBudOnStalk.NativeFieldInfoPtr__body = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "_body");
			VacBudOnStalk.NativeFieldInfoPtr__vacuumable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "_vacuumable");
			VacBudOnStalk.NativeFieldInfoPtr__preparingToRelease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "_preparingToRelease");
			VacBudOnStalk.NativeFieldInfoPtr__releaseAt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "_releaseAt");
			VacBudOnStalk.NativeFieldInfoPtr__playerTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "_playerTransform");
			VacBudOnStalk.NativeFieldInfoPtr_ReleasePrepTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "ReleasePrepTime");
			VacBudOnStalk.NativeFieldInfoPtr_VacForceAmplitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "VacForceAmplitude");
			VacBudOnStalk.NativeFieldInfoPtr__audioSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "_audioSrc");
			VacBudOnStalk.NativeFieldInfoPtr__regionMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "_regionMember");
			VacBudOnStalk.NativeFieldInfoPtr_OnDetached = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "OnDetached");
			VacBudOnStalk.NativeMethodInfoPtr_add_OnDetached_Public_add_Void_OnDetachedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675652);
			VacBudOnStalk.NativeMethodInfoPtr_remove_OnDetached_Public_rem_Void_OnDetachedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675653);
			VacBudOnStalk.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675654);
			VacBudOnStalk.NativeMethodInfoPtr_Attach_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675655);
			VacBudOnStalk.NativeMethodInfoPtr_Detach_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675656);
			VacBudOnStalk.NativeMethodInfoPtr_OnBeforeHibernationChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675657);
			VacBudOnStalk.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675658);
			VacBudOnStalk.NativeMethodInfoPtr_IsVacPending_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675659);
			VacBudOnStalk.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, 100675660);
		}

		// Token: 0x06005FB0 RID: 24496 RVA: 0x0020E74C File Offset: 0x0020C94C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141747, RefRangeEnd = 141748, XrefRangeStart = 141743, XrefRangeEnd = 141747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnDetached(VacBudOnStalk.OnDetachedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr_add_OnDetached_Public_add_Void_OnDetachedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FB1 RID: 24497 RVA: 0x0020E790 File Offset: 0x0020C990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141748, XrefRangeEnd = 141752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnDetached(VacBudOnStalk.OnDetachedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr_remove_OnDetached_Public_rem_Void_OnDetachedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FB2 RID: 24498 RVA: 0x0020E7D4 File Offset: 0x0020C9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141752, XrefRangeEnd = 141777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FB3 RID: 24499 RVA: 0x0020E808 File Offset: 0x0020CA08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141785, RefRangeEnd = 141786, XrefRangeStart = 141777, XrefRangeEnd = 141785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Attach(GameObject attachedObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(attachedObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr_Attach_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FB4 RID: 24500 RVA: 0x0020E84C File Offset: 0x0020CA4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 141794, RefRangeEnd = 141796, XrefRangeStart = 141786, XrefRangeEnd = 141794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Detach(bool destroyHolder = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref destroyHolder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr_Detach_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FB5 RID: 24501 RVA: 0x0020E88C File Offset: 0x0020CA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141796, XrefRangeEnd = 141797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnBeforeHibernationChanged(bool toHibernating)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref toHibernating;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr_OnBeforeHibernationChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FB6 RID: 24502 RVA: 0x0020E8CC File Offset: 0x0020CACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141797, XrefRangeEnd = 141808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FB7 RID: 24503 RVA: 0x0020E900 File Offset: 0x0020CB00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141812, RefRangeEnd = 141813, XrefRangeStart = 141808, XrefRangeEnd = 141812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsVacPending()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr_IsVacPending_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005FB8 RID: 24504 RVA: 0x0020E93C File Offset: 0x0020CB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141813, XrefRangeEnd = 141834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VacBudOnStalk() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FB9 RID: 24505 RVA: 0x00034234 File Offset: 0x00032434
		public VacBudOnStalk(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001EB4 RID: 7860
		// (get) Token: 0x06005FBA RID: 24506 RVA: 0x0020E978 File Offset: 0x0020CB78
		// (set) Token: 0x06005FBB RID: 24507 RVA: 0x0003423D File Offset: 0x0003243D
		public unsafe Rigidbody _body
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__body);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__body), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EB5 RID: 7861
		// (get) Token: 0x06005FBC RID: 24508 RVA: 0x0020E9A8 File Offset: 0x0020CBA8
		// (set) Token: 0x06005FBD RID: 24509 RVA: 0x0003425C File Offset: 0x0003245C
		public unsafe Vacuumable _vacuumable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__vacuumable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vacuumable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__vacuumable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EB6 RID: 7862
		// (get) Token: 0x06005FBE RID: 24510 RVA: 0x0020E9D8 File Offset: 0x0020CBD8
		// (set) Token: 0x06005FBF RID: 24511 RVA: 0x0003427B File Offset: 0x0003247B
		public unsafe bool _preparingToRelease
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__preparingToRelease);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__preparingToRelease)) = value;
			}
		}

		// Token: 0x17001EB7 RID: 7863
		// (get) Token: 0x06005FC0 RID: 24512 RVA: 0x0020EA00 File Offset: 0x0020CC00
		// (set) Token: 0x06005FC1 RID: 24513 RVA: 0x00034296 File Offset: 0x00032496
		public unsafe double _releaseAt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__releaseAt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__releaseAt)) = value;
			}
		}

		// Token: 0x17001EB8 RID: 7864
		// (get) Token: 0x06005FC2 RID: 24514 RVA: 0x0020EA28 File Offset: 0x0020CC28
		// (set) Token: 0x06005FC3 RID: 24515 RVA: 0x000342B1 File Offset: 0x000324B1
		public unsafe Transform _playerTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__playerTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__playerTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EB9 RID: 7865
		// (get) Token: 0x06005FC4 RID: 24516 RVA: 0x0020EA58 File Offset: 0x0020CC58
		// (set) Token: 0x06005FC5 RID: 24517 RVA: 0x000342D0 File Offset: 0x000324D0
		public unsafe float ReleasePrepTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr_ReleasePrepTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr_ReleasePrepTime)) = value;
			}
		}

		// Token: 0x17001EBA RID: 7866
		// (get) Token: 0x06005FC6 RID: 24518 RVA: 0x0020EA80 File Offset: 0x0020CC80
		// (set) Token: 0x06005FC7 RID: 24519 RVA: 0x000342EB File Offset: 0x000324EB
		public unsafe float VacForceAmplitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr_VacForceAmplitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr_VacForceAmplitude)) = value;
			}
		}

		// Token: 0x17001EBB RID: 7867
		// (get) Token: 0x06005FC8 RID: 24520 RVA: 0x0020EAA8 File Offset: 0x0020CCA8
		// (set) Token: 0x06005FC9 RID: 24521 RVA: 0x00034306 File Offset: 0x00032506
		public unsafe SECTR_PointSource _audioSrc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__audioSrc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__audioSrc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EBC RID: 7868
		// (get) Token: 0x06005FCA RID: 24522 RVA: 0x0020EAD8 File Offset: 0x0020CCD8
		// (set) Token: 0x06005FCB RID: 24523 RVA: 0x00034325 File Offset: 0x00032525
		public unsafe RegionMember _regionMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__regionMember);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegionMember>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr__regionMember), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EBD RID: 7869
		// (get) Token: 0x06005FCC RID: 24524 RVA: 0x0020EB08 File Offset: 0x0020CD08
		// (set) Token: 0x06005FCD RID: 24525 RVA: 0x00034344 File Offset: 0x00032544
		public unsafe VacBudOnStalk.OnDetachedDelegate OnDetached
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr_OnDetached);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacBudOnStalk.OnDetachedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacBudOnStalk.NativeFieldInfoPtr_OnDetached), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E81 RID: 16001
		private static readonly IntPtr NativeFieldInfoPtr__body;

		// Token: 0x04003E82 RID: 16002
		private static readonly IntPtr NativeFieldInfoPtr__vacuumable;

		// Token: 0x04003E83 RID: 16003
		private static readonly IntPtr NativeFieldInfoPtr__preparingToRelease;

		// Token: 0x04003E84 RID: 16004
		private static readonly IntPtr NativeFieldInfoPtr__releaseAt;

		// Token: 0x04003E85 RID: 16005
		private static readonly IntPtr NativeFieldInfoPtr__playerTransform;

		// Token: 0x04003E86 RID: 16006
		private static readonly IntPtr NativeFieldInfoPtr_ReleasePrepTime;

		// Token: 0x04003E87 RID: 16007
		private static readonly IntPtr NativeFieldInfoPtr_VacForceAmplitude;

		// Token: 0x04003E88 RID: 16008
		private static readonly IntPtr NativeFieldInfoPtr__audioSrc;

		// Token: 0x04003E89 RID: 16009
		private static readonly IntPtr NativeFieldInfoPtr__regionMember;

		// Token: 0x04003E8A RID: 16010
		private static readonly IntPtr NativeFieldInfoPtr_OnDetached;

		// Token: 0x04003E8B RID: 16011
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDetached_Public_add_Void_OnDetachedDelegate_0;

		// Token: 0x04003E8C RID: 16012
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDetached_Public_rem_Void_OnDetachedDelegate_0;

		// Token: 0x04003E8D RID: 16013
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003E8E RID: 16014
		private static readonly IntPtr NativeMethodInfoPtr_Attach_Public_Void_GameObject_0;

		// Token: 0x04003E8F RID: 16015
		private static readonly IntPtr NativeMethodInfoPtr_Detach_Private_Void_Boolean_0;

		// Token: 0x04003E90 RID: 16016
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeHibernationChanged_Private_Void_Boolean_0;

		// Token: 0x04003E91 RID: 16017
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003E92 RID: 16018
		private static readonly IntPtr NativeMethodInfoPtr_IsVacPending_Public_Boolean_0;

		// Token: 0x04003E93 RID: 16019
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200136C RID: 4972
		public sealed class OnDetachedDelegate : MulticastDelegate
		{
			// Token: 0x06016583 RID: 91523 RVA: 0x005582F8 File Offset: 0x005564F8
			// Note: this type is marked as 'beforefieldinit'.
			static OnDetachedDelegate()
			{
				Il2CppClassPointerStore<VacBudOnStalk.OnDetachedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "OnDetachedDelegate");
				VacBudOnStalk.OnDetachedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk.OnDetachedDelegate>.NativeClassPtr, 100675661);
				VacBudOnStalk.OnDetachedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk.OnDetachedDelegate>.NativeClassPtr, 100675662);
				VacBudOnStalk.OnDetachedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk.OnDetachedDelegate>.NativeClassPtr, 100675663);
				VacBudOnStalk.OnDetachedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk.OnDetachedDelegate>.NativeClassPtr, 100675664);
			}

			// Token: 0x06016584 RID: 91524 RVA: 0x0055836C File Offset: 0x0055656C
			[CallerCount(242)]
			[CachedScanResults(RefRangeStart = 92230, RefRangeEnd = 92472, XrefRangeStart = 92230, XrefRangeEnd = 92472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDetachedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VacBudOnStalk.OnDetachedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.OnDetachedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016585 RID: 91525 RVA: 0x005583C8 File Offset: 0x005565C8
			[CallerCount(0)]
			public unsafe void Invoke(bool destroyHolder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref destroyHolder;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.OnDetachedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016586 RID: 91526 RVA: 0x00558408 File Offset: 0x00556608
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(bool destroyHolder, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref destroyHolder;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.OnDetachedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06016587 RID: 91527 RVA: 0x00558478 File Offset: 0x00556678
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.OnDetachedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016588 RID: 91528 RVA: 0x000BDEB7 File Offset: 0x000BC0B7
			public OnDetachedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06016589 RID: 91529 RVA: 0x000BDEC0 File Offset: 0x000BC0C0
			public static implicit operator VacBudOnStalk.OnDetachedDelegate(Action<bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<VacBudOnStalk.OnDetachedDelegate>(A_0);
			}

			// Token: 0x0601658A RID: 91530 RVA: 0x000BDEC8 File Offset: 0x000BC0C8
			public static VacBudOnStalk.OnDetachedDelegate operator +(VacBudOnStalk.OnDetachedDelegate A_0, VacBudOnStalk.OnDetachedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VacBudOnStalk.OnDetachedDelegate>();
			}

			// Token: 0x0601658B RID: 91531 RVA: 0x000BDED6 File Offset: 0x000BC0D6
			public static VacBudOnStalk.OnDetachedDelegate operator -(VacBudOnStalk.OnDetachedDelegate A_0, VacBudOnStalk.OnDetachedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<VacBudOnStalk.OnDetachedDelegate>();
				}
				return result;
			}

			// Token: 0x0400E899 RID: 59545
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400E89A RID: 59546
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0;

			// Token: 0x0400E89B RID: 59547
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0;

			// Token: 0x0400E89C RID: 59548
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200136D RID: 4973
		[ObfuscatedName("MonomiPark.SlimeRancher.World.VacBudOnStalk+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601658C RID: 91532 RVA: 0x005584BC File Offset: 0x005566BC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<VacBudOnStalk.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VacBudOnStalk>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VacBudOnStalk.__c>.NativeClassPtr);
				VacBudOnStalk.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk.__c>.NativeClassPtr, "<>9");
				VacBudOnStalk.__c.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacBudOnStalk.__c>.NativeClassPtr, "<>9__19_0");
				VacBudOnStalk.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk.__c>.NativeClassPtr, 100675666);
				VacBudOnStalk.__c.NativeMethodInfoPtr___ctor_b__19_0_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacBudOnStalk.__c>.NativeClassPtr, 100675667);
			}

			// Token: 0x0601658D RID: 91533 RVA: 0x00558538 File Offset: 0x00556738
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VacBudOnStalk.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601658E RID: 91534 RVA: 0x00558574 File Offset: 0x00556774
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__19_0(bool <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacBudOnStalk.__c.NativeMethodInfoPtr___ctor_b__19_0_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601658F RID: 91535 RVA: 0x000BDEE7 File Offset: 0x000BC0E7
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073EB RID: 29675
			// (get) Token: 0x06016590 RID: 91536 RVA: 0x005585B4 File Offset: 0x005567B4
			// (set) Token: 0x06016591 RID: 91537 RVA: 0x000BDEF0 File Offset: 0x000BC0F0
			public unsafe static VacBudOnStalk.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VacBudOnStalk.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacBudOnStalk.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VacBudOnStalk.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073EC RID: 29676
			// (get) Token: 0x06016592 RID: 91538 RVA: 0x005585DC File Offset: 0x005567DC
			// (set) Token: 0x06016593 RID: 91539 RVA: 0x000BDF02 File Offset: 0x000BC102
			public unsafe static VacBudOnStalk.OnDetachedDelegate __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VacBudOnStalk.__c.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacBudOnStalk.OnDetachedDelegate>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VacBudOnStalk.__c.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E89D RID: 59549
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E89E RID: 59550
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x0400E89F RID: 59551
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8A0 RID: 59552
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__19_0_Internal_Void_Boolean_0;
		}
	}
}
