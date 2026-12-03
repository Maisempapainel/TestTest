using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using Il2CppMonomiPark.SlimeRancher.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000443 RID: 1091
	public class RadialObjectDiscoveryTrigger : SRBehaviour
	{
		// Token: 0x06005EA1 RID: 24225 RVA: 0x0020B3F4 File Offset: 0x002095F4
		// Note: this type is marked as 'beforefieldinit'.
		static RadialObjectDiscoveryTrigger()
		{
			Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "RadialObjectDiscoveryTrigger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr);
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_discoveryRadius");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryOriginOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_discoveryOriginOffset");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__colliderToRaycastCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_colliderToRaycastCheck");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__raycastLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_raycastLayers");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__hasDynamicPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_hasDynamicPosition");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__objectToDiscover = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_objectToDiscover");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__sharedIdToDiscover = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_sharedIdToDiscover");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_discoveryEvent");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__onDiscovered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_onDiscovered");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__repeatDiscoveryUntilCondition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_repeatDiscoveryUntilCondition");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__eventQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_eventQuery");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__repeatUntilQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_repeatUntilQuery");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__isDiscovered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_isDiscovered");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryRadiusSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_discoveryRadiusSqr");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_position");
			RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__playerJustDiscovered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, "_playerJustDiscovered");
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_add_OnDiscovered_Public_add_Void_UnityAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675528);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_remove_OnDiscovered_Public_rem_Void_UnityAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675529);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675530);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_GetIdToDiscover_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675531);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675532);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675533);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_CanStillDiscover_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675534);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_CheckCanSee_Private_Boolean_Collider_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675535);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_TryDiscover_Public_Void_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675536);
			RadialObjectDiscoveryTrigger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr, 100675537);
		}

		// Token: 0x06005EA2 RID: 24226 RVA: 0x0020B62C File Offset: 0x0020982C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140976, XrefRangeEnd = 140978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnDiscovered(UnityAction value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_add_OnDiscovered_Public_add_Void_UnityAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EA3 RID: 24227 RVA: 0x0020B670 File Offset: 0x00209870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140978, XrefRangeEnd = 140980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnDiscovered(UnityAction value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_remove_OnDiscovered_Public_rem_Void_UnityAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EA4 RID: 24228 RVA: 0x0020B6B4 File Offset: 0x002098B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140980, XrefRangeEnd = 140982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EA5 RID: 24229 RVA: 0x0020B6E8 File Offset: 0x002098E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140989, RefRangeEnd = 140990, XrefRangeStart = 140982, XrefRangeEnd = 140989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetIdToDiscover()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_GetIdToDiscover_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005EA6 RID: 24230 RVA: 0x0020B720 File Offset: 0x00209920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140990, XrefRangeEnd = 141016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EA7 RID: 24231 RVA: 0x0020B754 File Offset: 0x00209954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141016, XrefRangeEnd = 141020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EA8 RID: 24232 RVA: 0x0020B788 File Offset: 0x00209988
		[CallerCount(0)]
		public unsafe bool CanStillDiscover()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_CanStillDiscover_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005EA9 RID: 24233 RVA: 0x0020B7C4 File Offset: 0x002099C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141020, XrefRangeEnd = 141038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCanSee(Collider visibilityCollider, Vector3 playerPos, Quaternion playerAim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(visibilityCollider);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerAim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_CheckCanSee_Private_Boolean_Collider_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005EAA RID: 24234 RVA: 0x0020B830 File Offset: 0x00209A30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141044, RefRangeEnd = 141045, XrefRangeStart = 141038, XrefRangeEnd = 141044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryDiscover(Vector3 playerPos, Quaternion playerAim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref playerPos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerAim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr_TryDiscover_Public_Void_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EAB RID: 24235 RVA: 0x0020B87C File Offset: 0x00209A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141045, XrefRangeEnd = 141060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadialObjectDiscoveryTrigger() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadialObjectDiscoveryTrigger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadialObjectDiscoveryTrigger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EAC RID: 24236 RVA: 0x000337F9 File Offset: 0x000319F9
		public RadialObjectDiscoveryTrigger(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E5D RID: 7773
		// (get) Token: 0x06005EAD RID: 24237 RVA: 0x0020B8B8 File Offset: 0x00209AB8
		// (set) Token: 0x06005EAE RID: 24238 RVA: 0x00033802 File Offset: 0x00031A02
		public unsafe float _discoveryRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryRadius)) = value;
			}
		}

		// Token: 0x17001E5E RID: 7774
		// (get) Token: 0x06005EAF RID: 24239 RVA: 0x0020B8E0 File Offset: 0x00209AE0
		// (set) Token: 0x06005EB0 RID: 24240 RVA: 0x0003381D File Offset: 0x00031A1D
		public unsafe Vector3 _discoveryOriginOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryOriginOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryOriginOffset)) = value;
			}
		}

		// Token: 0x17001E5F RID: 7775
		// (get) Token: 0x06005EB1 RID: 24241 RVA: 0x0020B908 File Offset: 0x00209B08
		// (set) Token: 0x06005EB2 RID: 24242 RVA: 0x00033838 File Offset: 0x00031A38
		public Optional<Collider> _colliderToRaycastCheck
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__colliderToRaycastCheck);
				return new Optional<Collider>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Optional<Collider>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__colliderToRaycastCheck), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Optional<Collider>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001E60 RID: 7776
		// (get) Token: 0x06005EB3 RID: 24243 RVA: 0x0020B938 File Offset: 0x00209B38
		// (set) Token: 0x06005EB4 RID: 24244 RVA: 0x00033866 File Offset: 0x00031A66
		public unsafe LayerMask _raycastLayers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__raycastLayers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__raycastLayers)) = value;
			}
		}

		// Token: 0x17001E61 RID: 7777
		// (get) Token: 0x06005EB5 RID: 24245 RVA: 0x0020B960 File Offset: 0x00209B60
		// (set) Token: 0x06005EB6 RID: 24246 RVA: 0x00033881 File Offset: 0x00031A81
		public unsafe bool _hasDynamicPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__hasDynamicPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__hasDynamicPosition)) = value;
			}
		}

		// Token: 0x17001E62 RID: 7778
		// (get) Token: 0x06005EB7 RID: 24247 RVA: 0x0020B988 File Offset: 0x00209B88
		// (set) Token: 0x06005EB8 RID: 24248 RVA: 0x0003389C File Offset: 0x00031A9C
		public unsafe IdHandler _objectToDiscover
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__objectToDiscover);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__objectToDiscover), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E63 RID: 7779
		// (get) Token: 0x06005EB9 RID: 24249 RVA: 0x0020B9B8 File Offset: 0x00209BB8
		// (set) Token: 0x06005EBA RID: 24250 RVA: 0x000338BB File Offset: 0x00031ABB
		public unsafe IdAsset _sharedIdToDiscover
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__sharedIdToDiscover);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__sharedIdToDiscover), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E64 RID: 7780
		// (get) Token: 0x06005EBB RID: 24251 RVA: 0x0020B9E8 File Offset: 0x00209BE8
		// (set) Token: 0x06005EBC RID: 24252 RVA: 0x000338DA File Offset: 0x00031ADA
		public unsafe StringEventProducer _discoveryEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E65 RID: 7781
		// (get) Token: 0x06005EBD RID: 24253 RVA: 0x0020BA18 File Offset: 0x00209C18
		// (set) Token: 0x06005EBE RID: 24254 RVA: 0x000338F9 File Offset: 0x00031AF9
		public unsafe UnityEvent _onDiscovered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__onDiscovered);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__onDiscovered), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E66 RID: 7782
		// (get) Token: 0x06005EBF RID: 24255 RVA: 0x0020BA48 File Offset: 0x00209C48
		// (set) Token: 0x06005EC0 RID: 24256 RVA: 0x00033918 File Offset: 0x00031B18
		public unsafe CompositeQueryComponent _repeatDiscoveryUntilCondition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__repeatDiscoveryUntilCondition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompositeQueryComponent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__repeatDiscoveryUntilCondition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E67 RID: 7783
		// (get) Token: 0x06005EC1 RID: 24257 RVA: 0x0020BA78 File Offset: 0x00209C78
		// (set) Token: 0x06005EC2 RID: 24258 RVA: 0x00033937 File Offset: 0x00031B37
		public unsafe Query _eventQuery
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__eventQuery);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Query>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__eventQuery), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E68 RID: 7784
		// (get) Token: 0x06005EC3 RID: 24259 RVA: 0x0020BAA8 File Offset: 0x00209CA8
		// (set) Token: 0x06005EC4 RID: 24260 RVA: 0x00033956 File Offset: 0x00031B56
		public unsafe Query _repeatUntilQuery
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__repeatUntilQuery);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Query>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__repeatUntilQuery), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E69 RID: 7785
		// (get) Token: 0x06005EC5 RID: 24261 RVA: 0x0020BAD8 File Offset: 0x00209CD8
		// (set) Token: 0x06005EC6 RID: 24262 RVA: 0x00033975 File Offset: 0x00031B75
		public unsafe bool _isDiscovered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__isDiscovered);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__isDiscovered)) = value;
			}
		}

		// Token: 0x17001E6A RID: 7786
		// (get) Token: 0x06005EC7 RID: 24263 RVA: 0x0020BB00 File Offset: 0x00209D00
		// (set) Token: 0x06005EC8 RID: 24264 RVA: 0x00033990 File Offset: 0x00031B90
		public unsafe double _discoveryRadiusSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryRadiusSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__discoveryRadiusSqr)) = value;
			}
		}

		// Token: 0x17001E6B RID: 7787
		// (get) Token: 0x06005EC9 RID: 24265 RVA: 0x0020BB28 File Offset: 0x00209D28
		// (set) Token: 0x06005ECA RID: 24266 RVA: 0x000339AB File Offset: 0x00031BAB
		public unsafe Vector3 _position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__position)) = value;
			}
		}

		// Token: 0x17001E6C RID: 7788
		// (get) Token: 0x06005ECB RID: 24267 RVA: 0x0020BB50 File Offset: 0x00209D50
		// (set) Token: 0x06005ECC RID: 24268 RVA: 0x000339C6 File Offset: 0x00031BC6
		public unsafe bool _playerJustDiscovered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__playerJustDiscovered);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadialObjectDiscoveryTrigger.NativeFieldInfoPtr__playerJustDiscovered)) = value;
			}
		}

		// Token: 0x04003DE1 RID: 15841
		private static readonly IntPtr NativeFieldInfoPtr__discoveryRadius;

		// Token: 0x04003DE2 RID: 15842
		private static readonly IntPtr NativeFieldInfoPtr__discoveryOriginOffset;

		// Token: 0x04003DE3 RID: 15843
		private static readonly IntPtr NativeFieldInfoPtr__colliderToRaycastCheck;

		// Token: 0x04003DE4 RID: 15844
		private static readonly IntPtr NativeFieldInfoPtr__raycastLayers;

		// Token: 0x04003DE5 RID: 15845
		private static readonly IntPtr NativeFieldInfoPtr__hasDynamicPosition;

		// Token: 0x04003DE6 RID: 15846
		private static readonly IntPtr NativeFieldInfoPtr__objectToDiscover;

		// Token: 0x04003DE7 RID: 15847
		private static readonly IntPtr NativeFieldInfoPtr__sharedIdToDiscover;

		// Token: 0x04003DE8 RID: 15848
		private static readonly IntPtr NativeFieldInfoPtr__discoveryEvent;

		// Token: 0x04003DE9 RID: 15849
		private static readonly IntPtr NativeFieldInfoPtr__onDiscovered;

		// Token: 0x04003DEA RID: 15850
		private static readonly IntPtr NativeFieldInfoPtr__repeatDiscoveryUntilCondition;

		// Token: 0x04003DEB RID: 15851
		private static readonly IntPtr NativeFieldInfoPtr__eventQuery;

		// Token: 0x04003DEC RID: 15852
		private static readonly IntPtr NativeFieldInfoPtr__repeatUntilQuery;

		// Token: 0x04003DED RID: 15853
		private static readonly IntPtr NativeFieldInfoPtr__isDiscovered;

		// Token: 0x04003DEE RID: 15854
		private static readonly IntPtr NativeFieldInfoPtr__discoveryRadiusSqr;

		// Token: 0x04003DEF RID: 15855
		private static readonly IntPtr NativeFieldInfoPtr__position;

		// Token: 0x04003DF0 RID: 15856
		private static readonly IntPtr NativeFieldInfoPtr__playerJustDiscovered;

		// Token: 0x04003DF1 RID: 15857
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDiscovered_Public_add_Void_UnityAction_0;

		// Token: 0x04003DF2 RID: 15858
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDiscovered_Public_rem_Void_UnityAction_0;

		// Token: 0x04003DF3 RID: 15859
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04003DF4 RID: 15860
		private static readonly IntPtr NativeMethodInfoPtr_GetIdToDiscover_Private_String_0;

		// Token: 0x04003DF5 RID: 15861
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003DF6 RID: 15862
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003DF7 RID: 15863
		private static readonly IntPtr NativeMethodInfoPtr_CanStillDiscover_Private_Boolean_0;

		// Token: 0x04003DF8 RID: 15864
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanSee_Private_Boolean_Collider_Vector3_Quaternion_0;

		// Token: 0x04003DF9 RID: 15865
		private static readonly IntPtr NativeMethodInfoPtr_TryDiscover_Public_Void_Vector3_Quaternion_0;

		// Token: 0x04003DFA RID: 15866
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
