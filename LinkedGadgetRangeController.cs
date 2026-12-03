using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player.PlayerItems;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200036E RID: 878
	public class LinkedGadgetRangeController : MonoBehaviour
	{
		// Token: 0x06004CB2 RID: 19634 RVA: 0x001D60F4 File Offset: 0x001D42F4
		// Note: this type is marked as 'beforefieldinit'.
		static LinkedGadgetRangeController()
		{
			Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "LinkedGadgetRangeController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr);
			LinkedGadgetRangeController.NativeFieldInfoPtr__rangeMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, "_rangeMesh");
			LinkedGadgetRangeController.NativeFieldInfoPtr__rangeDecal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, "_rangeDecal");
			LinkedGadgetRangeController.NativeFieldInfoPtr__gadgetItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, "_gadgetItem");
			LinkedGadgetRangeController.NativeFieldInfoPtr_IS_VALID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, "IS_VALID");
			LinkedGadgetRangeController.NativeMethodInfoPtr_SetScale_Public_Void_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, 100673995);
			LinkedGadgetRangeController.NativeMethodInfoPtr_SetScale_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, 100673996);
			LinkedGadgetRangeController.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, 100673997);
			LinkedGadgetRangeController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, 100673998);
			LinkedGadgetRangeController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr, 100673999);
		}

		// Token: 0x06004CB3 RID: 19635 RVA: 0x001D61D8 File Offset: 0x001D43D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 124124, RefRangeEnd = 124125, XrefRangeStart = 124118, XrefRangeEnd = 124124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScale(GadgetDefinition gadgetDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedGadgetRangeController.NativeMethodInfoPtr_SetScale_Public_Void_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CB4 RID: 19636 RVA: 0x001D621C File Offset: 0x001D441C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124125, XrefRangeEnd = 124127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScale(float scale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref scale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedGadgetRangeController.NativeMethodInfoPtr_SetScale_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CB5 RID: 19637 RVA: 0x001D625C File Offset: 0x001D445C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124127, XrefRangeEnd = 124139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedGadgetRangeController.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CB6 RID: 19638 RVA: 0x001D6290 File Offset: 0x001D4490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124139, XrefRangeEnd = 124156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedGadgetRangeController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CB7 RID: 19639 RVA: 0x001D62C4 File Offset: 0x001D44C4
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LinkedGadgetRangeController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LinkedGadgetRangeController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedGadgetRangeController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CB8 RID: 19640 RVA: 0x000290A1 File Offset: 0x000272A1
		public LinkedGadgetRangeController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001880 RID: 6272
		// (get) Token: 0x06004CB9 RID: 19641 RVA: 0x001D6300 File Offset: 0x001D4500
		// (set) Token: 0x06004CBA RID: 19642 RVA: 0x000290AA File Offset: 0x000272AA
		public unsafe MeshRenderer _rangeMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkedGadgetRangeController.NativeFieldInfoPtr__rangeMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkedGadgetRangeController.NativeFieldInfoPtr__rangeMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001881 RID: 6273
		// (get) Token: 0x06004CBB RID: 19643 RVA: 0x001D6330 File Offset: 0x001D4530
		// (set) Token: 0x06004CBC RID: 19644 RVA: 0x000290C9 File Offset: 0x000272C9
		public unsafe DecalProjector _rangeDecal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkedGadgetRangeController.NativeFieldInfoPtr__rangeDecal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalProjector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkedGadgetRangeController.NativeFieldInfoPtr__rangeDecal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001882 RID: 6274
		// (get) Token: 0x06004CBD RID: 19645 RVA: 0x001D6360 File Offset: 0x001D4560
		// (set) Token: 0x06004CBE RID: 19646 RVA: 0x000290E8 File Offset: 0x000272E8
		public unsafe GadgetItem _gadgetItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkedGadgetRangeController.NativeFieldInfoPtr__gadgetItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkedGadgetRangeController.NativeFieldInfoPtr__gadgetItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001883 RID: 6275
		// (get) Token: 0x06004CBF RID: 19647 RVA: 0x001D6390 File Offset: 0x001D4590
		// (set) Token: 0x06004CC0 RID: 19648 RVA: 0x00029107 File Offset: 0x00027307
		public unsafe static int IS_VALID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(LinkedGadgetRangeController.NativeFieldInfoPtr_IS_VALID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LinkedGadgetRangeController.NativeFieldInfoPtr_IS_VALID, (void*)(&value));
			}
		}

		// Token: 0x0400331E RID: 13086
		private static readonly IntPtr NativeFieldInfoPtr__rangeMesh;

		// Token: 0x0400331F RID: 13087
		private static readonly IntPtr NativeFieldInfoPtr__rangeDecal;

		// Token: 0x04003320 RID: 13088
		private static readonly IntPtr NativeFieldInfoPtr__gadgetItem;

		// Token: 0x04003321 RID: 13089
		private static readonly IntPtr NativeFieldInfoPtr_IS_VALID;

		// Token: 0x04003322 RID: 13090
		private static readonly IntPtr NativeMethodInfoPtr_SetScale_Public_Void_GadgetDefinition_0;

		// Token: 0x04003323 RID: 13091
		private static readonly IntPtr NativeMethodInfoPtr_SetScale_Public_Void_Single_0;

		// Token: 0x04003324 RID: 13092
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04003325 RID: 13093
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003326 RID: 13094
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
