using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A57 RID: 2647
	[Serializable]
	public class VacPaletteSlotMaterial : Il2CppSystem.Object
	{
		// Token: 0x0600D6F5 RID: 55029 RVA: 0x00395418 File Offset: 0x00393618
		// Note: this type is marked as 'beforefieldinit'.
		static VacPaletteSlotMaterial()
		{
			Il2CppClassPointerStore<VacPaletteSlotMaterial>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "VacPaletteSlotMaterial");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VacPaletteSlotMaterial>.NativeClassPtr);
			VacPaletteSlotMaterial.NativeFieldInfoPtr_Slot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacPaletteSlotMaterial>.NativeClassPtr, "Slot");
			VacPaletteSlotMaterial.NativeFieldInfoPtr_Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacPaletteSlotMaterial>.NativeClassPtr, "Material");
			VacPaletteSlotMaterial.NativeFieldInfoPtr_Attachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacPaletteSlotMaterial>.NativeClassPtr, "Attachment");
			VacPaletteSlotMaterial.NativeMethodInfoPtr_Clone_Public_VacPaletteSlotMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteSlotMaterial>.NativeClassPtr, 100689189);
			VacPaletteSlotMaterial.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteSlotMaterial>.NativeClassPtr, 100689190);
		}

		// Token: 0x0600D6F6 RID: 55030 RVA: 0x003954AC File Offset: 0x003936AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259105, XrefRangeEnd = 259111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VacPaletteSlotMaterial Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteSlotMaterial.NativeMethodInfoPtr_Clone_Public_VacPaletteSlotMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VacPaletteSlotMaterial>(intPtr3) : null;
		}

		// Token: 0x0600D6F7 RID: 55031 RVA: 0x003954EC File Offset: 0x003936EC
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VacPaletteSlotMaterial() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VacPaletteSlotMaterial>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteSlotMaterial.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6F8 RID: 55032 RVA: 0x00072BC3 File Offset: 0x00070DC3
		public VacPaletteSlotMaterial(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004408 RID: 17416
		// (get) Token: 0x0600D6F9 RID: 55033 RVA: 0x00395528 File Offset: 0x00393728
		// (set) Token: 0x0600D6FA RID: 55034 RVA: 0x00072BCC File Offset: 0x00070DCC
		public unsafe PaletteSlotIdentifier Slot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteSlotMaterial.NativeFieldInfoPtr_Slot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteSlotIdentifier>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteSlotMaterial.NativeFieldInfoPtr_Slot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004409 RID: 17417
		// (get) Token: 0x0600D6FB RID: 55035 RVA: 0x00395558 File Offset: 0x00393758
		// (set) Token: 0x0600D6FC RID: 55036 RVA: 0x00072BEB File Offset: 0x00070DEB
		public unsafe Material Material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteSlotMaterial.NativeFieldInfoPtr_Material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteSlotMaterial.NativeFieldInfoPtr_Material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700440A RID: 17418
		// (get) Token: 0x0600D6FD RID: 55037 RVA: 0x00395588 File Offset: 0x00393788
		// (set) Token: 0x0600D6FE RID: 55038 RVA: 0x00072C0A File Offset: 0x00070E0A
		public unsafe GameObject Attachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteSlotMaterial.NativeFieldInfoPtr_Attachment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteSlotMaterial.NativeFieldInfoPtr_Attachment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008C2A RID: 35882
		private static readonly IntPtr NativeFieldInfoPtr_Slot;

		// Token: 0x04008C2B RID: 35883
		private static readonly IntPtr NativeFieldInfoPtr_Material;

		// Token: 0x04008C2C RID: 35884
		private static readonly IntPtr NativeFieldInfoPtr_Attachment;

		// Token: 0x04008C2D RID: 35885
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_VacPaletteSlotMaterial_0;

		// Token: 0x04008C2E RID: 35886
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
