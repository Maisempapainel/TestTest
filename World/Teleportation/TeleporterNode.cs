using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Player.FirstPersonScreenEffects;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.Teleportation
{
	// Token: 0x0200045F RID: 1119
	public class TeleporterNode : MonoBehaviour
	{
		// Token: 0x060060D3 RID: 24787 RVA: 0x002121C8 File Offset: 0x002103C8
		// Note: this type is marked as 'beforefieldinit'.
		static TeleporterNode()
		{
			Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.Teleportation", "TeleporterNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr);
			TeleporterNode.NativeFieldInfoPtr__departFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_departFX");
			TeleporterNode.NativeFieldInfoPtr__departSfx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_departSfx");
			TeleporterNode.NativeFieldInfoPtr__activeFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_activeFX");
			TeleporterNode.NativeFieldInfoPtr__arriveFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_arriveFX");
			TeleporterNode.NativeFieldInfoPtr__arrivedScreenFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_arrivedScreenFX");
			TeleporterNode.NativeFieldInfoPtr__arriveSfx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_arriveSfx");
			TeleporterNode.NativeFieldInfoPtr__arriveGamepadFeedback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_arriveGamepadFeedback");
			TeleporterNode.NativeFieldInfoPtr__destinationLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_destinationLocation");
			TeleporterNode.NativeFieldInfoPtr__isBoatRide = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_isBoatRide");
			TeleporterNode.NativeFieldInfoPtr__waitForExternalActivation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_waitForExternalActivation");
			TeleporterNode.NativeFieldInfoPtr__waitForTriggerExit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_waitForTriggerExit");
			TeleporterNode.NativeFieldInfoPtr__hasDestination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_hasDestination");
			TeleporterNode.NativeFieldInfoPtr_Network = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "Network");
			TeleporterNode.NativeFieldInfoPtr__gadget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_gadget");
			TeleporterNode.NativeFieldInfoPtr__camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_camera");
			TeleporterNode.NativeFieldInfoPtr__waitForTriggerExitRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_waitForTriggerExitRequired");
			TeleporterNode.NativeFieldInfoPtr__cacheFieldOfView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_cacheFieldOfView");
			TeleporterNode.NativeFieldInfoPtr__fovTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_fovTimer");
			TeleporterNode.NativeFieldInfoPtr__fovCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_fovCurve");
			TeleporterNode.NativeFieldInfoPtr__teleportEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, "_teleportEvent");
			TeleporterNode.NativeMethodInfoPtr_get_NodeId_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675796);
			TeleporterNode.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675797);
			TeleporterNode.NativeMethodInfoPtr_get_EulerRotation_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675798);
			TeleporterNode.NativeMethodInfoPtr_get_IsBoatRide_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675799);
			TeleporterNode.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675800);
			TeleporterNode.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675801);
			TeleporterNode.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675802);
			TeleporterNode.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675803);
			TeleporterNode.NativeMethodInfoPtr_RegisterSelf_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675804);
			TeleporterNode.NativeMethodInfoPtr_DeregisterSelf_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675805);
			TeleporterNode.NativeMethodInfoPtr_ExternalActivate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675806);
			TeleporterNode.NativeMethodInfoPtr_IsLinkActive_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675807);
			TeleporterNode.NativeMethodInfoPtr_OnDepart_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675808);
			TeleporterNode.NativeMethodInfoPtr_BeforeArrive_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675809);
			TeleporterNode.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675810);
			TeleporterNode.NativeMethodInfoPtr_OnArrive_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675811);
			TeleporterNode.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675812);
			TeleporterNode.NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675813);
			TeleporterNode.NativeMethodInfoPtr_OnLinkRegistered_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675814);
			TeleporterNode.NativeMethodInfoPtr_UpdateFX_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675815);
			TeleporterNode.NativeMethodInfoPtr_IsWaitForTriggerExitRequired_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675816);
			TeleporterNode.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr, 100675817);
		}

		// Token: 0x17001F2D RID: 7981
		// (get) Token: 0x060060D4 RID: 24788 RVA: 0x00212540 File Offset: 0x00210740
		public unsafe virtual string NodeId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TeleporterNode.NativeMethodInfoPtr_get_NodeId_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001F2E RID: 7982
		// (get) Token: 0x060060D5 RID: 24789 RVA: 0x00212584 File Offset: 0x00210784
		public unsafe Vector3 Position
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 142785, RefRangeEnd = 142787, XrefRangeStart = 142780, XrefRangeEnd = 142785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001F2F RID: 7983
		// (get) Token: 0x060060D6 RID: 24790 RVA: 0x002125C0 File Offset: 0x002107C0
		public unsafe Vector3 EulerRotation
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 142792, RefRangeEnd = 142794, XrefRangeStart = 142787, XrefRangeEnd = 142792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_get_EulerRotation_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001F30 RID: 7984
		// (get) Token: 0x060060D7 RID: 24791 RVA: 0x002125FC File Offset: 0x002107FC
		public unsafe bool IsBoatRide
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_get_IsBoatRide_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060060D8 RID: 24792 RVA: 0x00212638 File Offset: 0x00210838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142794, XrefRangeEnd = 142817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TeleporterNode.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060D9 RID: 24793 RVA: 0x00212674 File Offset: 0x00210874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142817, XrefRangeEnd = 142818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060DA RID: 24794 RVA: 0x002126A8 File Offset: 0x002108A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142818, XrefRangeEnd = 142819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060DB RID: 24795 RVA: 0x002126DC File Offset: 0x002108DC
		[CallerCount(0)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060DC RID: 24796 RVA: 0x00212710 File Offset: 0x00210910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142819, XrefRangeEnd = 142829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterSelf()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TeleporterNode.NativeMethodInfoPtr_RegisterSelf_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060DD RID: 24797 RVA: 0x0021274C File Offset: 0x0021094C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142829, XrefRangeEnd = 142839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DeregisterSelf()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TeleporterNode.NativeMethodInfoPtr_DeregisterSelf_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060DE RID: 24798 RVA: 0x00212788 File Offset: 0x00210988
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142840, RefRangeEnd = 142842, XrefRangeStart = 142839, XrefRangeEnd = 142840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExternalActivate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_ExternalActivate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060DF RID: 24799 RVA: 0x002127BC File Offset: 0x002109BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142842, XrefRangeEnd = 142847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsLinkActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TeleporterNode.NativeMethodInfoPtr_IsLinkActive_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060E0 RID: 24800 RVA: 0x00212804 File Offset: 0x00210A04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142847, XrefRangeEnd = 142874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDepart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TeleporterNode.NativeMethodInfoPtr_OnDepart_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060E1 RID: 24801 RVA: 0x00212840 File Offset: 0x00210A40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142875, RefRangeEnd = 142877, XrefRangeStart = 142874, XrefRangeEnd = 142875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeforeArrive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_BeforeArrive_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060E2 RID: 24802 RVA: 0x00212874 File Offset: 0x00210A74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142877, XrefRangeEnd = 142881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060E3 RID: 24803 RVA: 0x002128A8 File Offset: 0x00210AA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 142916, RefRangeEnd = 142919, XrefRangeStart = 142881, XrefRangeEnd = 142916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnArrive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_OnArrive_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060E4 RID: 24804 RVA: 0x002128DC File Offset: 0x00210ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142919, XrefRangeEnd = 142936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060E5 RID: 24805 RVA: 0x00212920 File Offset: 0x00210B20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142936, XrefRangeEnd = 142938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerExit(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060E6 RID: 24806 RVA: 0x00212964 File Offset: 0x00210B64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142939, RefRangeEnd = 142941, XrefRangeStart = 142938, XrefRangeEnd = 142939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnLinkRegistered()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_OnLinkRegistered_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060E7 RID: 24807 RVA: 0x00212998 File Offset: 0x00210B98
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 142946, RefRangeEnd = 142955, XrefRangeStart = 142941, XrefRangeEnd = 142946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFX()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_UpdateFX_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060E8 RID: 24808 RVA: 0x002129CC File Offset: 0x00210BCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142985, RefRangeEnd = 142986, XrefRangeStart = 142955, XrefRangeEnd = 142985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsWaitForTriggerExitRequired()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr_IsWaitForTriggerExitRequired_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060E9 RID: 24809 RVA: 0x00212A08 File Offset: 0x00210C08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142987, RefRangeEnd = 142989, XrefRangeStart = 142986, XrefRangeEnd = 142987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterNode() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleporterNode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNode.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060EA RID: 24810 RVA: 0x00034BA0 File Offset: 0x00032DA0
		public TeleporterNode(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F19 RID: 7961
		// (get) Token: 0x060060EB RID: 24811 RVA: 0x00212A44 File Offset: 0x00210C44
		// (set) Token: 0x060060EC RID: 24812 RVA: 0x00034BA9 File Offset: 0x00032DA9
		public unsafe GameObject _departFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__departFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__departFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F1A RID: 7962
		// (get) Token: 0x060060ED RID: 24813 RVA: 0x00212A74 File Offset: 0x00210C74
		// (set) Token: 0x060060EE RID: 24814 RVA: 0x00034BC8 File Offset: 0x00032DC8
		public unsafe SECTR_AudioCue _departSfx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__departSfx);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__departSfx), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F1B RID: 7963
		// (get) Token: 0x060060EF RID: 24815 RVA: 0x00212AA4 File Offset: 0x00210CA4
		// (set) Token: 0x060060F0 RID: 24816 RVA: 0x00034BE7 File Offset: 0x00032DE7
		public unsafe GameObject _activeFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__activeFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__activeFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F1C RID: 7964
		// (get) Token: 0x060060F1 RID: 24817 RVA: 0x00212AD4 File Offset: 0x00210CD4
		// (set) Token: 0x060060F2 RID: 24818 RVA: 0x00034C06 File Offset: 0x00032E06
		public unsafe GameObject _arriveFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__arriveFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__arriveFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F1D RID: 7965
		// (get) Token: 0x060060F3 RID: 24819 RVA: 0x00212B04 File Offset: 0x00210D04
		// (set) Token: 0x060060F4 RID: 24820 RVA: 0x00034C25 File Offset: 0x00032E25
		public unsafe FirstPersonScreenEffects.ScreenEffectsOneShot _arrivedScreenFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__arrivedScreenFX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__arrivedScreenFX)) = value;
			}
		}

		// Token: 0x17001F1E RID: 7966
		// (get) Token: 0x060060F5 RID: 24821 RVA: 0x00212B2C File Offset: 0x00210D2C
		// (set) Token: 0x060060F6 RID: 24822 RVA: 0x00034C40 File Offset: 0x00032E40
		public unsafe SECTR_AudioCue _arriveSfx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__arriveSfx);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__arriveSfx), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F1F RID: 7967
		// (get) Token: 0x060060F7 RID: 24823 RVA: 0x00212B5C File Offset: 0x00210D5C
		// (set) Token: 0x060060F8 RID: 24824 RVA: 0x00034C5F File Offset: 0x00032E5F
		public unsafe GamepadFeedback _arriveGamepadFeedback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__arriveGamepadFeedback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadFeedback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__arriveGamepadFeedback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F20 RID: 7968
		// (get) Token: 0x060060F9 RID: 24825 RVA: 0x00212B8C File Offset: 0x00210D8C
		// (set) Token: 0x060060FA RID: 24826 RVA: 0x00034C7E File Offset: 0x00032E7E
		public unsafe Transform _destinationLocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__destinationLocation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__destinationLocation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F21 RID: 7969
		// (get) Token: 0x060060FB RID: 24827 RVA: 0x00212BBC File Offset: 0x00210DBC
		// (set) Token: 0x060060FC RID: 24828 RVA: 0x00034C9D File Offset: 0x00032E9D
		public unsafe bool _isBoatRide
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__isBoatRide);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__isBoatRide)) = value;
			}
		}

		// Token: 0x17001F22 RID: 7970
		// (get) Token: 0x060060FD RID: 24829 RVA: 0x00212BE4 File Offset: 0x00210DE4
		// (set) Token: 0x060060FE RID: 24830 RVA: 0x00034CB8 File Offset: 0x00032EB8
		public unsafe bool _waitForExternalActivation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__waitForExternalActivation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__waitForExternalActivation)) = value;
			}
		}

		// Token: 0x17001F23 RID: 7971
		// (get) Token: 0x060060FF RID: 24831 RVA: 0x00212C0C File Offset: 0x00210E0C
		// (set) Token: 0x06006100 RID: 24832 RVA: 0x00034CD3 File Offset: 0x00032ED3
		public unsafe bool _waitForTriggerExit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__waitForTriggerExit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__waitForTriggerExit)) = value;
			}
		}

		// Token: 0x17001F24 RID: 7972
		// (get) Token: 0x06006101 RID: 24833 RVA: 0x00212C34 File Offset: 0x00210E34
		// (set) Token: 0x06006102 RID: 24834 RVA: 0x00034CEE File Offset: 0x00032EEE
		public unsafe bool _hasDestination
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__hasDestination);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__hasDestination)) = value;
			}
		}

		// Token: 0x17001F25 RID: 7973
		// (get) Token: 0x06006103 RID: 24835 RVA: 0x00212C5C File Offset: 0x00210E5C
		// (set) Token: 0x06006104 RID: 24836 RVA: 0x00034D09 File Offset: 0x00032F09
		public unsafe TeleportNetwork Network
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr_Network);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleportNetwork>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr_Network), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F26 RID: 7974
		// (get) Token: 0x06006105 RID: 24837 RVA: 0x00212C8C File Offset: 0x00210E8C
		// (set) Token: 0x06006106 RID: 24838 RVA: 0x00034D28 File Offset: 0x00032F28
		public unsafe Gadget _gadget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__gadget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__gadget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F27 RID: 7975
		// (get) Token: 0x06006107 RID: 24839 RVA: 0x00212CBC File Offset: 0x00210EBC
		// (set) Token: 0x06006108 RID: 24840 RVA: 0x00034D47 File Offset: 0x00032F47
		public unsafe Camera _camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F28 RID: 7976
		// (get) Token: 0x06006109 RID: 24841 RVA: 0x00212CEC File Offset: 0x00210EEC
		// (set) Token: 0x0600610A RID: 24842 RVA: 0x00034D66 File Offset: 0x00032F66
		public unsafe bool _waitForTriggerExitRequired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__waitForTriggerExitRequired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__waitForTriggerExitRequired)) = value;
			}
		}

		// Token: 0x17001F29 RID: 7977
		// (get) Token: 0x0600610B RID: 24843 RVA: 0x00212D14 File Offset: 0x00210F14
		// (set) Token: 0x0600610C RID: 24844 RVA: 0x00034D81 File Offset: 0x00032F81
		public unsafe float _cacheFieldOfView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__cacheFieldOfView);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__cacheFieldOfView)) = value;
			}
		}

		// Token: 0x17001F2A RID: 7978
		// (get) Token: 0x0600610D RID: 24845 RVA: 0x00212D3C File Offset: 0x00210F3C
		// (set) Token: 0x0600610E RID: 24846 RVA: 0x00034D9C File Offset: 0x00032F9C
		public unsafe float _fovTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__fovTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__fovTimer)) = value;
			}
		}

		// Token: 0x17001F2B RID: 7979
		// (get) Token: 0x0600610F RID: 24847 RVA: 0x00212D64 File Offset: 0x00210F64
		// (set) Token: 0x06006110 RID: 24848 RVA: 0x00034DB7 File Offset: 0x00032FB7
		public unsafe AnimationCurve _fovCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__fovCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__fovCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F2C RID: 7980
		// (get) Token: 0x06006111 RID: 24849 RVA: 0x00212D94 File Offset: 0x00210F94
		// (set) Token: 0x06006112 RID: 24850 RVA: 0x00034DD6 File Offset: 0x00032FD6
		public unsafe StringEventProducer _teleportEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__teleportEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNode.NativeFieldInfoPtr__teleportEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F3C RID: 16188
		private static readonly IntPtr NativeFieldInfoPtr__departFX;

		// Token: 0x04003F3D RID: 16189
		private static readonly IntPtr NativeFieldInfoPtr__departSfx;

		// Token: 0x04003F3E RID: 16190
		private static readonly IntPtr NativeFieldInfoPtr__activeFX;

		// Token: 0x04003F3F RID: 16191
		private static readonly IntPtr NativeFieldInfoPtr__arriveFX;

		// Token: 0x04003F40 RID: 16192
		private static readonly IntPtr NativeFieldInfoPtr__arrivedScreenFX;

		// Token: 0x04003F41 RID: 16193
		private static readonly IntPtr NativeFieldInfoPtr__arriveSfx;

		// Token: 0x04003F42 RID: 16194
		private static readonly IntPtr NativeFieldInfoPtr__arriveGamepadFeedback;

		// Token: 0x04003F43 RID: 16195
		private static readonly IntPtr NativeFieldInfoPtr__destinationLocation;

		// Token: 0x04003F44 RID: 16196
		private static readonly IntPtr NativeFieldInfoPtr__isBoatRide;

		// Token: 0x04003F45 RID: 16197
		private static readonly IntPtr NativeFieldInfoPtr__waitForExternalActivation;

		// Token: 0x04003F46 RID: 16198
		private static readonly IntPtr NativeFieldInfoPtr__waitForTriggerExit;

		// Token: 0x04003F47 RID: 16199
		private static readonly IntPtr NativeFieldInfoPtr__hasDestination;

		// Token: 0x04003F48 RID: 16200
		private static readonly IntPtr NativeFieldInfoPtr_Network;

		// Token: 0x04003F49 RID: 16201
		private static readonly IntPtr NativeFieldInfoPtr__gadget;

		// Token: 0x04003F4A RID: 16202
		private static readonly IntPtr NativeFieldInfoPtr__camera;

		// Token: 0x04003F4B RID: 16203
		private static readonly IntPtr NativeFieldInfoPtr__waitForTriggerExitRequired;

		// Token: 0x04003F4C RID: 16204
		private static readonly IntPtr NativeFieldInfoPtr__cacheFieldOfView;

		// Token: 0x04003F4D RID: 16205
		private static readonly IntPtr NativeFieldInfoPtr__fovTimer;

		// Token: 0x04003F4E RID: 16206
		private static readonly IntPtr NativeFieldInfoPtr__fovCurve;

		// Token: 0x04003F4F RID: 16207
		private static readonly IntPtr NativeFieldInfoPtr__teleportEvent;

		// Token: 0x04003F50 RID: 16208
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeId_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04003F51 RID: 16209
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_get_Vector3_0;

		// Token: 0x04003F52 RID: 16210
		private static readonly IntPtr NativeMethodInfoPtr_get_EulerRotation_Public_get_Vector3_0;

		// Token: 0x04003F53 RID: 16211
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBoatRide_Public_get_Boolean_0;

		// Token: 0x04003F54 RID: 16212
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0;

		// Token: 0x04003F55 RID: 16213
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04003F56 RID: 16214
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003F57 RID: 16215
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003F58 RID: 16216
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSelf_Protected_Virtual_New_Void_0;

		// Token: 0x04003F59 RID: 16217
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterSelf_Protected_Virtual_New_Void_0;

		// Token: 0x04003F5A RID: 16218
		private static readonly IntPtr NativeMethodInfoPtr_ExternalActivate_Public_Void_0;

		// Token: 0x04003F5B RID: 16219
		private static readonly IntPtr NativeMethodInfoPtr_IsLinkActive_Public_Virtual_New_Boolean_0;

		// Token: 0x04003F5C RID: 16220
		private static readonly IntPtr NativeMethodInfoPtr_OnDepart_Public_Virtual_New_Void_0;

		// Token: 0x04003F5D RID: 16221
		private static readonly IntPtr NativeMethodInfoPtr_BeforeArrive_Public_Void_0;

		// Token: 0x04003F5E RID: 16222
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003F5F RID: 16223
		private static readonly IntPtr NativeMethodInfoPtr_OnArrive_Public_Void_0;

		// Token: 0x04003F60 RID: 16224
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0;

		// Token: 0x04003F61 RID: 16225
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0;

		// Token: 0x04003F62 RID: 16226
		private static readonly IntPtr NativeMethodInfoPtr_OnLinkRegistered_Public_Void_0;

		// Token: 0x04003F63 RID: 16227
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFX_Protected_Void_0;

		// Token: 0x04003F64 RID: 16228
		private static readonly IntPtr NativeMethodInfoPtr_IsWaitForTriggerExitRequired_Private_Boolean_0;

		// Token: 0x04003F65 RID: 16229
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
