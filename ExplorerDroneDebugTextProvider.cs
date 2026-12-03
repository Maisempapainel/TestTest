using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C01 RID: 3073
	public class ExplorerDroneDebugTextProvider : MonoBehaviour
	{
		// Token: 0x0600FA91 RID: 64145 RVA: 0x00406C14 File Offset: 0x00404E14
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDroneDebugTextProvider()
		{
			Il2CppClassPointerStore<ExplorerDroneDebugTextProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ExplorerDroneDebugTextProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneDebugTextProvider>.NativeClassPtr);
			ExplorerDroneDebugTextProvider.NativeFieldInfoPtr__stringBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneDebugTextProvider>.NativeClassPtr, "_stringBuilder");
			ExplorerDroneDebugTextProvider.NativeFieldInfoPtr_resourceCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneDebugTextProvider>.NativeClassPtr, "resourceCount");
			ExplorerDroneDebugTextProvider.NativeFieldInfoPtr_resourceTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneDebugTextProvider>.NativeClassPtr, "resourceTypeCount");
			ExplorerDroneDebugTextProvider.NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneDebugTextProvider>.NativeClassPtr, 100694033);
			ExplorerDroneDebugTextProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneDebugTextProvider>.NativeClassPtr, 100694034);
		}

		// Token: 0x0600FA92 RID: 64146 RVA: 0x00406CA8 File Offset: 0x00404EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318332, XrefRangeEnd = 318343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetDebugHUDText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneDebugTextProvider.NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600FA93 RID: 64147 RVA: 0x00406CE0 File Offset: 0x00404EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318343, XrefRangeEnd = 318349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneDebugTextProvider() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneDebugTextProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneDebugTextProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA94 RID: 64148 RVA: 0x00086A48 File Offset: 0x00084C48
		public ExplorerDroneDebugTextProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170050CB RID: 20683
		// (get) Token: 0x0600FA95 RID: 64149 RVA: 0x00406D1C File Offset: 0x00404F1C
		// (set) Token: 0x0600FA96 RID: 64150 RVA: 0x00086A51 File Offset: 0x00084C51
		public unsafe StringBuilder _stringBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneDebugTextProvider.NativeFieldInfoPtr__stringBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneDebugTextProvider.NativeFieldInfoPtr__stringBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050CC RID: 20684
		// (get) Token: 0x0600FA97 RID: 64151 RVA: 0x00406D4C File Offset: 0x00404F4C
		// (set) Token: 0x0600FA98 RID: 64152 RVA: 0x00086A70 File Offset: 0x00084C70
		public unsafe string resourceCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneDebugTextProvider.NativeFieldInfoPtr_resourceCount);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneDebugTextProvider.NativeFieldInfoPtr_resourceCount), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170050CD RID: 20685
		// (get) Token: 0x0600FA99 RID: 64153 RVA: 0x00406D74 File Offset: 0x00404F74
		// (set) Token: 0x0600FA9A RID: 64154 RVA: 0x00086A8F File Offset: 0x00084C8F
		public unsafe string resourceTypeCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneDebugTextProvider.NativeFieldInfoPtr_resourceTypeCount);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneDebugTextProvider.NativeFieldInfoPtr_resourceTypeCount), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400A2B4 RID: 41652
		private static readonly IntPtr NativeFieldInfoPtr__stringBuilder;

		// Token: 0x0400A2B5 RID: 41653
		private static readonly IntPtr NativeFieldInfoPtr_resourceCount;

		// Token: 0x0400A2B6 RID: 41654
		private static readonly IntPtr NativeFieldInfoPtr_resourceTypeCount;

		// Token: 0x0400A2B7 RID: 41655
		private static readonly IntPtr NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0;

		// Token: 0x0400A2B8 RID: 41656
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
