using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A46 RID: 2630
	public class ApplyPalette : SRBehaviour
	{
		// Token: 0x0600D63B RID: 54843 RVA: 0x00392AFC File Offset: 0x00390CFC
		// Note: this type is marked as 'beforefieldinit'.
		static ApplyPalette()
		{
			Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "ApplyPalette");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr);
			ApplyPalette.NativeFieldInfoPtr__targetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr, "_targetType");
			ApplyPalette.NativeFieldInfoPtr__paletteSlotAssignments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr, "_paletteSlotAssignments");
			ApplyPalette.NativeMethodInfoPtr_get_Target_Public_get_PaletteTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr, 100689096);
			ApplyPalette.NativeMethodInfoPtr_get_PaletteSlotAssignments_Public_get_Il2CppReferenceArray_1_PaletteSlotAssignment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr, 100689097);
			ApplyPalette.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr, 100689098);
			ApplyPalette.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr, 100689099);
			ApplyPalette.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr, 100689100);
		}

		// Token: 0x170043DC RID: 17372
		// (get) Token: 0x0600D63C RID: 54844 RVA: 0x00392BB8 File Offset: 0x00390DB8
		public unsafe PaletteTarget Target
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.NativeMethodInfoPtr_get_Target_Public_get_PaletteTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PaletteTarget>(intPtr3) : null;
			}
		}

		// Token: 0x170043DD RID: 17373
		// (get) Token: 0x0600D63D RID: 54845 RVA: 0x00392BF8 File Offset: 0x00390DF8
		public unsafe Il2CppReferenceArray<ApplyPalette.PaletteSlotAssignment> PaletteSlotAssignments
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.NativeMethodInfoPtr_get_PaletteSlotAssignments_Public_get_Il2CppReferenceArray_1_PaletteSlotAssignment_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ApplyPalette.PaletteSlotAssignment>>(intPtr3) : null;
			}
		}

		// Token: 0x0600D63E RID: 54846 RVA: 0x00392C38 File Offset: 0x00390E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258251, XrefRangeEnd = 258262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D63F RID: 54847 RVA: 0x00392C6C File Offset: 0x00390E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258262, XrefRangeEnd = 258273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D640 RID: 54848 RVA: 0x00392CA0 File Offset: 0x00390EA0
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ApplyPalette() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D641 RID: 54849 RVA: 0x00072717 File Offset: 0x00070917
		public ApplyPalette(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170043DA RID: 17370
		// (get) Token: 0x0600D642 RID: 54850 RVA: 0x00392CDC File Offset: 0x00390EDC
		// (set) Token: 0x0600D643 RID: 54851 RVA: 0x00072720 File Offset: 0x00070920
		public unsafe PaletteTarget _targetType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.NativeFieldInfoPtr__targetType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteTarget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.NativeFieldInfoPtr__targetType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043DB RID: 17371
		// (get) Token: 0x0600D644 RID: 54852 RVA: 0x00392D0C File Offset: 0x00390F0C
		// (set) Token: 0x0600D645 RID: 54853 RVA: 0x0007273F File Offset: 0x0007093F
		public unsafe Il2CppReferenceArray<ApplyPalette.PaletteSlotAssignment> _paletteSlotAssignments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.NativeFieldInfoPtr__paletteSlotAssignments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ApplyPalette.PaletteSlotAssignment>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.NativeFieldInfoPtr__paletteSlotAssignments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008BB3 RID: 35763
		private static readonly IntPtr NativeFieldInfoPtr__targetType;

		// Token: 0x04008BB4 RID: 35764
		private static readonly IntPtr NativeFieldInfoPtr__paletteSlotAssignments;

		// Token: 0x04008BB5 RID: 35765
		private static readonly IntPtr NativeMethodInfoPtr_get_Target_Public_get_PaletteTarget_0;

		// Token: 0x04008BB6 RID: 35766
		private static readonly IntPtr NativeMethodInfoPtr_get_PaletteSlotAssignments_Public_get_Il2CppReferenceArray_1_PaletteSlotAssignment_0;

		// Token: 0x04008BB7 RID: 35767
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04008BB8 RID: 35768
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04008BB9 RID: 35769
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001678 RID: 5752
		[Serializable]
		public class PaletteSlotAssignment : Il2CppSystem.Object
		{
			// Token: 0x06017E52 RID: 97874 RVA: 0x005A15EC File Offset: 0x0059F7EC
			// Note: this type is marked as 'beforefieldinit'.
			static PaletteSlotAssignment()
			{
				Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ApplyPalette>.NativeClassPtr, "PaletteSlotAssignment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr);
				ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_paletteSlotIdentifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr, "paletteSlotIdentifier");
				ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_attachmentTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr, "attachmentTransform");
				ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_renderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr, "renderers");
				ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr__attachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr, "_attachment");
				ApplyPalette.PaletteSlotAssignment.NativeMethodInfoPtr_get_Attachment_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr, 100689101);
				ApplyPalette.PaletteSlotAssignment.NativeMethodInfoPtr_AttachNewAttachment_Public_GameObject_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr, 100689102);
				ApplyPalette.PaletteSlotAssignment.NativeMethodInfoPtr_DetatchAttachmnet_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr, 100689103);
				ApplyPalette.PaletteSlotAssignment.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr, 100689104);
			}

			// Token: 0x17007A9B RID: 31387
			// (get) Token: 0x06017E53 RID: 97875 RVA: 0x005A16B8 File Offset: 0x0059F8B8
			public unsafe GameObject Attachment
			{
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.PaletteSlotAssignment.NativeMethodInfoPtr_get_Attachment_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
				}
			}

			// Token: 0x06017E54 RID: 97876 RVA: 0x005A16F8 File Offset: 0x0059F8F8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 258236, RefRangeEnd = 258238, XrefRangeStart = 258217, XrefRangeEnd = 258236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GameObject AttachNewAttachment(GameObject prefabObject)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prefabObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.PaletteSlotAssignment.NativeMethodInfoPtr_AttachNewAttachment_Public_GameObject_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}

			// Token: 0x06017E55 RID: 97877 RVA: 0x005A1748 File Offset: 0x0059F948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258238, XrefRangeEnd = 258251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void DetatchAttachmnet()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.PaletteSlotAssignment.NativeMethodInfoPtr_DetatchAttachmnet_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017E56 RID: 97878 RVA: 0x005A177C File Offset: 0x0059F97C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PaletteSlotAssignment() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ApplyPalette.PaletteSlotAssignment>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyPalette.PaletteSlotAssignment.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017E57 RID: 97879 RVA: 0x000CA3EA File Offset: 0x000C85EA
			public PaletteSlotAssignment(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007A97 RID: 31383
			// (get) Token: 0x06017E58 RID: 97880 RVA: 0x005A17B8 File Offset: 0x0059F9B8
			// (set) Token: 0x06017E59 RID: 97881 RVA: 0x000CA3F3 File Offset: 0x000C85F3
			public unsafe PaletteSlotIdentifier paletteSlotIdentifier
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_paletteSlotIdentifier);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteSlotIdentifier>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_paletteSlotIdentifier), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007A98 RID: 31384
			// (get) Token: 0x06017E5A RID: 97882 RVA: 0x005A17E8 File Offset: 0x0059F9E8
			// (set) Token: 0x06017E5B RID: 97883 RVA: 0x000CA412 File Offset: 0x000C8612
			public unsafe Transform attachmentTransform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_attachmentTransform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_attachmentTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007A99 RID: 31385
			// (get) Token: 0x06017E5C RID: 97884 RVA: 0x005A1818 File Offset: 0x0059FA18
			// (set) Token: 0x06017E5D RID: 97885 RVA: 0x000CA431 File Offset: 0x000C8631
			public unsafe Il2CppReferenceArray<Renderer> renderers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_renderers);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Renderer>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr_renderers), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007A9A RID: 31386
			// (get) Token: 0x06017E5E RID: 97886 RVA: 0x005A1848 File Offset: 0x0059FA48
			// (set) Token: 0x06017E5F RID: 97887 RVA: 0x000CA450 File Offset: 0x000C8650
			public unsafe GameObject _attachment
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr__attachment);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyPalette.PaletteSlotAssignment.NativeFieldInfoPtr__attachment), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F774 RID: 63348
			private static readonly IntPtr NativeFieldInfoPtr_paletteSlotIdentifier;

			// Token: 0x0400F775 RID: 63349
			private static readonly IntPtr NativeFieldInfoPtr_attachmentTransform;

			// Token: 0x0400F776 RID: 63350
			private static readonly IntPtr NativeFieldInfoPtr_renderers;

			// Token: 0x0400F777 RID: 63351
			private static readonly IntPtr NativeFieldInfoPtr__attachment;

			// Token: 0x0400F778 RID: 63352
			private static readonly IntPtr NativeMethodInfoPtr_get_Attachment_Public_get_GameObject_0;

			// Token: 0x0400F779 RID: 63353
			private static readonly IntPtr NativeMethodInfoPtr_AttachNewAttachment_Public_GameObject_GameObject_0;

			// Token: 0x0400F77A RID: 63354
			private static readonly IntPtr NativeMethodInfoPtr_DetatchAttachmnet_Public_Void_0;

			// Token: 0x0400F77B RID: 63355
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
