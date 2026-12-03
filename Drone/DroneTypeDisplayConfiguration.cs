using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200088E RID: 2190
	public class DroneTypeDisplayConfiguration : ScriptableObject
	{
		// Token: 0x0600B1DD RID: 45533 RVA: 0x0031D9EC File Offset: 0x0031BBEC
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTypeDisplayConfiguration()
		{
			Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneTypeDisplayConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr);
			DroneTypeDisplayConfiguration.NativeFieldInfoPtr__rancherDroneIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr, "_rancherDroneIcon");
			DroneTypeDisplayConfiguration.NativeFieldInfoPtr__rancherDroneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr, "_rancherDroneName");
			DroneTypeDisplayConfiguration.NativeFieldInfoPtr__explorerDroneIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr, "_explorerDroneIcon");
			DroneTypeDisplayConfiguration.NativeFieldInfoPtr__explorerDroneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr, "_explorerDroneName");
			DroneTypeDisplayConfiguration.NativeMethodInfoPtr_PickDroneTypeSprite_Public_Sprite_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr, 100685082);
			DroneTypeDisplayConfiguration.NativeMethodInfoPtr_PickDroneTypeName_Public_LocalizedString_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr, 100685083);
			DroneTypeDisplayConfiguration.NativeMethodInfoPtr_PickDroneTypeIconAndName_Public_Void_DroneType_byref_Sprite_byref_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr, 100685084);
			DroneTypeDisplayConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr, 100685085);
		}

		// Token: 0x0600B1DE RID: 45534 RVA: 0x0031DABC File Offset: 0x0031BCBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226234, RefRangeEnd = 226236, XrefRangeStart = 226234, XrefRangeEnd = 226234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sprite PickDroneTypeSprite(DroneType droneType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref droneType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTypeDisplayConfiguration.NativeMethodInfoPtr_PickDroneTypeSprite_Public_Sprite_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x0600B1DF RID: 45535 RVA: 0x0031DB08 File Offset: 0x0031BD08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 226236, RefRangeEnd = 226237, XrefRangeStart = 226236, XrefRangeEnd = 226236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedString PickDroneTypeName(DroneType droneType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref droneType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTypeDisplayConfiguration.NativeMethodInfoPtr_PickDroneTypeName_Public_LocalizedString_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600B1E0 RID: 45536 RVA: 0x0031DB54 File Offset: 0x0031BD54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226237, XrefRangeEnd = 226249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PickDroneTypeIconAndName(DroneType droneType, out Sprite icon, out LocalizedString displayName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref droneType;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(DroneTypeDisplayConfiguration.NativeMethodInfoPtr_PickDroneTypeIconAndName_Public_Void_DroneType_byref_Sprite_byref_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			icon = ((intPtr5 == 0) ? null : new Sprite(intPtr5));
			IntPtr intPtr6 = intPtr2;
			displayName = ((intPtr6 == 0) ? null : new LocalizedString(intPtr6));
		}

		// Token: 0x0600B1E1 RID: 45537 RVA: 0x0031DBD8 File Offset: 0x0031BDD8
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTypeDisplayConfiguration() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTypeDisplayConfiguration>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTypeDisplayConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1E2 RID: 45538 RVA: 0x0005F1D1 File Offset: 0x0005D3D1
		public DroneTypeDisplayConfiguration(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037DE RID: 14302
		// (get) Token: 0x0600B1E3 RID: 45539 RVA: 0x0031DC14 File Offset: 0x0031BE14
		// (set) Token: 0x0600B1E4 RID: 45540 RVA: 0x0005F1DA File Offset: 0x0005D3DA
		public unsafe Sprite _rancherDroneIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTypeDisplayConfiguration.NativeFieldInfoPtr__rancherDroneIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTypeDisplayConfiguration.NativeFieldInfoPtr__rancherDroneIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037DF RID: 14303
		// (get) Token: 0x0600B1E5 RID: 45541 RVA: 0x0031DC44 File Offset: 0x0031BE44
		// (set) Token: 0x0600B1E6 RID: 45542 RVA: 0x0005F1F9 File Offset: 0x0005D3F9
		public unsafe LocalizedString _rancherDroneName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTypeDisplayConfiguration.NativeFieldInfoPtr__rancherDroneName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTypeDisplayConfiguration.NativeFieldInfoPtr__rancherDroneName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037E0 RID: 14304
		// (get) Token: 0x0600B1E7 RID: 45543 RVA: 0x0031DC74 File Offset: 0x0031BE74
		// (set) Token: 0x0600B1E8 RID: 45544 RVA: 0x0005F218 File Offset: 0x0005D418
		public unsafe Sprite _explorerDroneIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTypeDisplayConfiguration.NativeFieldInfoPtr__explorerDroneIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTypeDisplayConfiguration.NativeFieldInfoPtr__explorerDroneIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037E1 RID: 14305
		// (get) Token: 0x0600B1E9 RID: 45545 RVA: 0x0031DCA4 File Offset: 0x0031BEA4
		// (set) Token: 0x0600B1EA RID: 45546 RVA: 0x0005F237 File Offset: 0x0005D437
		public unsafe LocalizedString _explorerDroneName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTypeDisplayConfiguration.NativeFieldInfoPtr__explorerDroneName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTypeDisplayConfiguration.NativeFieldInfoPtr__explorerDroneName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007467 RID: 29799
		private static readonly IntPtr NativeFieldInfoPtr__rancherDroneIcon;

		// Token: 0x04007468 RID: 29800
		private static readonly IntPtr NativeFieldInfoPtr__rancherDroneName;

		// Token: 0x04007469 RID: 29801
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneIcon;

		// Token: 0x0400746A RID: 29802
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneName;

		// Token: 0x0400746B RID: 29803
		private static readonly IntPtr NativeMethodInfoPtr_PickDroneTypeSprite_Public_Sprite_DroneType_0;

		// Token: 0x0400746C RID: 29804
		private static readonly IntPtr NativeMethodInfoPtr_PickDroneTypeName_Public_LocalizedString_DroneType_0;

		// Token: 0x0400746D RID: 29805
		private static readonly IntPtr NativeMethodInfoPtr_PickDroneTypeIconAndName_Public_Void_DroneType_byref_Sprite_byref_LocalizedString_0;

		// Token: 0x0400746E RID: 29806
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
