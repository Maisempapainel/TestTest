using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000881 RID: 2177
	public class DroneInfoWidget : MonoBehaviour
	{
		// Token: 0x0600B017 RID: 45079 RVA: 0x00318848 File Offset: 0x00316A48
		// Note: this type is marked as 'beforefieldinit'.
		static DroneInfoWidget()
		{
			Il2CppClassPointerStore<DroneInfoWidget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneInfoWidget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneInfoWidget>.NativeClassPtr);
			DroneInfoWidget.NativeFieldInfoPtr__icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneInfoWidget>.NativeClassPtr, "_icon");
			DroneInfoWidget.NativeFieldInfoPtr__textLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneInfoWidget>.NativeClassPtr, "_textLabel");
			DroneInfoWidget.NativeMethodInfoPtr_SetDisplay_Public_Void_Sprite_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneInfoWidget>.NativeClassPtr, 100684957);
			DroneInfoWidget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneInfoWidget>.NativeClassPtr, 100684958);
		}

		// Token: 0x0600B018 RID: 45080 RVA: 0x003188C8 File Offset: 0x00316AC8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 224731, RefRangeEnd = 224735, XrefRangeStart = 224714, XrefRangeEnd = 224731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDisplay(Sprite icon, LocalizedString text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(icon);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneInfoWidget.NativeMethodInfoPtr_SetDisplay_Public_Void_Sprite_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B019 RID: 45081 RVA: 0x0031891C File Offset: 0x00316B1C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneInfoWidget() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneInfoWidget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneInfoWidget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B01A RID: 45082 RVA: 0x0005DDF7 File Offset: 0x0005BFF7
		public DroneInfoWidget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003740 RID: 14144
		// (get) Token: 0x0600B01B RID: 45083 RVA: 0x00318958 File Offset: 0x00316B58
		// (set) Token: 0x0600B01C RID: 45084 RVA: 0x0005DE00 File Offset: 0x0005C000
		public unsafe Image _icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneInfoWidget.NativeFieldInfoPtr__icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneInfoWidget.NativeFieldInfoPtr__icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003741 RID: 14145
		// (get) Token: 0x0600B01D RID: 45085 RVA: 0x00318988 File Offset: 0x00316B88
		// (set) Token: 0x0600B01E RID: 45086 RVA: 0x0005DE1F File Offset: 0x0005C01F
		public unsafe LocalizeStringEvent _textLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneInfoWidget.NativeFieldInfoPtr__textLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneInfoWidget.NativeFieldInfoPtr__textLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007352 RID: 29522
		private static readonly IntPtr NativeFieldInfoPtr__icon;

		// Token: 0x04007353 RID: 29523
		private static readonly IntPtr NativeFieldInfoPtr__textLabel;

		// Token: 0x04007354 RID: 29524
		private static readonly IntPtr NativeMethodInfoPtr_SetDisplay_Public_Void_Sprite_LocalizedString_0;

		// Token: 0x04007355 RID: 29525
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
