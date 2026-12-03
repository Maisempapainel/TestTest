using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000433 RID: 1075
	public static class GadgetLayerHelpers : Il2CppSystem.Object
	{
		// Token: 0x06005DC6 RID: 24006 RVA: 0x00208B58 File Offset: 0x00206D58
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetLayerHelpers()
		{
			Il2CppClassPointerStore<GadgetLayerHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "GadgetLayerHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetLayerHelpers>.NativeClassPtr);
			GadgetLayerHelpers.NativeFieldInfoPtr_DETERMINE_AND_APPLY_LAYER_CHANGES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLayerHelpers>.NativeClassPtr, "DETERMINE_AND_APPLY_LAYER_CHANGES");
			GadgetLayerHelpers.NativeMethodInfoPtr_DetermineLayerChanges_Public_Static_Void_Gadget_List_1_LayerChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLayerHelpers>.NativeClassPtr, 100675449);
			GadgetLayerHelpers.NativeMethodInfoPtr_FindLayerChanges_Private_Static_Void_Boolean_Transform_IReadOnlyList_1_GameObject_List_1_LayerChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLayerHelpers>.NativeClassPtr, 100675450);
			GadgetLayerHelpers.NativeMethodInfoPtr_FindObjectsThatNeedDefaultLayer_Private_Static_Void_Transform_List_1_LayerChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLayerHelpers>.NativeClassPtr, 100675451);
			GadgetLayerHelpers.NativeMethodInfoPtr_DetermineAndApplyLayerChanges_Public_Static_Void_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLayerHelpers>.NativeClassPtr, 100675452);
		}

		// Token: 0x06005DC7 RID: 24007 RVA: 0x00208BEC File Offset: 0x00206DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140118, XrefRangeEnd = 140123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DetermineLayerChanges(Gadget gadget, List<LayerChange> changes)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(changes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLayerHelpers.NativeMethodInfoPtr_DetermineLayerChanges_Public_Static_Void_Gadget_List_1_LayerChange_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DC8 RID: 24008 RVA: 0x00208C34 File Offset: 0x00206E34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 140169, RefRangeEnd = 140172, XrefRangeStart = 140123, XrefRangeEnd = 140169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FindLayerChanges(bool gadgetCanBePickedUp, Transform transform, IReadOnlyList<GameObject> overlayIgnoredObjects, List<LayerChange> changes)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref gadgetCanBePickedUp;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overlayIgnoredObjects);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(changes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLayerHelpers.NativeMethodInfoPtr_FindLayerChanges_Private_Static_Void_Boolean_Transform_IReadOnlyList_1_GameObject_List_1_LayerChange_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DC9 RID: 24009 RVA: 0x00208C9C File Offset: 0x00206E9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 140202, RefRangeEnd = 140204, XrefRangeStart = 140172, XrefRangeEnd = 140202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FindObjectsThatNeedDefaultLayer(Transform transform, List<LayerChange> changes)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(changes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLayerHelpers.NativeMethodInfoPtr_FindObjectsThatNeedDefaultLayer_Private_Static_Void_Transform_List_1_LayerChange_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DCA RID: 24010 RVA: 0x00208CE4 File Offset: 0x00206EE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140234, RefRangeEnd = 140235, XrefRangeStart = 140204, XrefRangeEnd = 140234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DetermineAndApplyLayerChanges(Gadget gadget)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLayerHelpers.NativeMethodInfoPtr_DetermineAndApplyLayerChanges_Public_Static_Void_Gadget_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DCB RID: 24011 RVA: 0x0003301A File Offset: 0x0003121A
		public GadgetLayerHelpers(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E1B RID: 7707
		// (get) Token: 0x06005DCC RID: 24012 RVA: 0x00208D1C File Offset: 0x00206F1C
		// (set) Token: 0x06005DCD RID: 24013 RVA: 0x00033023 File Offset: 0x00031223
		public unsafe static List<LayerChange> DETERMINE_AND_APPLY_LAYER_CHANGES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GadgetLayerHelpers.NativeFieldInfoPtr_DETERMINE_AND_APPLY_LAYER_CHANGES, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LayerChange>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetLayerHelpers.NativeFieldInfoPtr_DETERMINE_AND_APPLY_LAYER_CHANGES, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003D64 RID: 15716
		private static readonly IntPtr NativeFieldInfoPtr_DETERMINE_AND_APPLY_LAYER_CHANGES;

		// Token: 0x04003D65 RID: 15717
		private static readonly IntPtr NativeMethodInfoPtr_DetermineLayerChanges_Public_Static_Void_Gadget_List_1_LayerChange_0;

		// Token: 0x04003D66 RID: 15718
		private static readonly IntPtr NativeMethodInfoPtr_FindLayerChanges_Private_Static_Void_Boolean_Transform_IReadOnlyList_1_GameObject_List_1_LayerChange_0;

		// Token: 0x04003D67 RID: 15719
		private static readonly IntPtr NativeMethodInfoPtr_FindObjectsThatNeedDefaultLayer_Private_Static_Void_Transform_List_1_LayerChange_0;

		// Token: 0x04003D68 RID: 15720
		private static readonly IntPtr NativeMethodInfoPtr_DetermineAndApplyLayerChanges_Public_Static_Void_Gadget_0;
	}
}
