using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Audio;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200088C RID: 2188
	[Serializable]
	public class DroneTabSetup : Il2CppSystem.Object
	{
		// Token: 0x0600B1C6 RID: 45510 RVA: 0x0031D5A0 File Offset: 0x0031B7A0
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTabSetup()
		{
			Il2CppClassPointerStore<DroneTabSetup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneTabSetup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTabSetup>.NativeClassPtr);
			DroneTabSetup.NativeFieldInfoPtr_DisplayText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTabSetup>.NativeClassPtr, "DisplayText");
			DroneTabSetup.NativeFieldInfoPtr_OnOpenedCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTabSetup>.NativeClassPtr, "OnOpenedCue");
			DroneTabSetup.NativeFieldInfoPtr_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTabSetup>.NativeClassPtr, "Target");
			DroneTabSetup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTabSetup>.NativeClassPtr, 100685075);
		}

		// Token: 0x0600B1C7 RID: 45511 RVA: 0x0031D620 File Offset: 0x0031B820
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTabSetup() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTabSetup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTabSetup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1C8 RID: 45512 RVA: 0x0005F0F6 File Offset: 0x0005D2F6
		public DroneTabSetup(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037D8 RID: 14296
		// (get) Token: 0x0600B1C9 RID: 45513 RVA: 0x0031D65C File Offset: 0x0031B85C
		// (set) Token: 0x0600B1CA RID: 45514 RVA: 0x0005F0FF File Offset: 0x0005D2FF
		public unsafe LocalizedString DisplayText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabSetup.NativeFieldInfoPtr_DisplayText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabSetup.NativeFieldInfoPtr_DisplayText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037D9 RID: 14297
		// (get) Token: 0x0600B1CB RID: 45515 RVA: 0x0031D68C File Offset: 0x0031B88C
		// (set) Token: 0x0600B1CC RID: 45516 RVA: 0x0005F11E File Offset: 0x0005D31E
		public UIAudioCueHandle OnOpenedCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabSetup.NativeFieldInfoPtr_OnOpenedCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabSetup.NativeFieldInfoPtr_OnOpenedCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037DA RID: 14298
		// (get) Token: 0x0600B1CD RID: 45517 RVA: 0x0031D6BC File Offset: 0x0031B8BC
		// (set) Token: 0x0600B1CE RID: 45518 RVA: 0x0005F14C File Offset: 0x0005D34C
		public unsafe Transform Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabSetup.NativeFieldInfoPtr_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabSetup.NativeFieldInfoPtr_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400745A RID: 29786
		private static readonly IntPtr NativeFieldInfoPtr_DisplayText;

		// Token: 0x0400745B RID: 29787
		private static readonly IntPtr NativeFieldInfoPtr_OnOpenedCue;

		// Token: 0x0400745C RID: 29788
		private static readonly IntPtr NativeFieldInfoPtr_Target;

		// Token: 0x0400745D RID: 29789
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
