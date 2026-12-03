using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A4A RID: 2634
	public class IPaletteApplicator : Il2CppObjectBase
	{
		// Token: 0x0600D67F RID: 54911 RVA: 0x003937B8 File Offset: 0x003919B8
		// Note: this type is marked as 'beforefieldinit'.
		static IPaletteApplicator()
		{
			Il2CppClassPointerStore<IPaletteApplicator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "IPaletteApplicator");
			IPaletteApplicator.NativeMethodInfoPtr_SetupForTarget_Public_Abstract_Virtual_New_Void_PaletteTarget_ApplyPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPaletteApplicator>.NativeClassPtr, 100689123);
			IPaletteApplicator.NativeMethodInfoPtr_RemoveFromTarget_Public_Abstract_Virtual_New_Void_PaletteTarget_ApplyPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPaletteApplicator>.NativeClassPtr, 100689124);
			IPaletteApplicator.NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Void_PaletteTarget_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPaletteApplicator>.NativeClassPtr, 100689125);
		}

		// Token: 0x0600D680 RID: 54912 RVA: 0x0039381C File Offset: 0x00391A1C
		[CallerCount(0)]
		public unsafe virtual void SetupForTarget(PaletteTarget target, ApplyPalette applyTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(applyTo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPaletteApplicator.NativeMethodInfoPtr_SetupForTarget_Public_Abstract_Virtual_New_Void_PaletteTarget_ApplyPalette_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D681 RID: 54913 RVA: 0x0039387C File Offset: 0x00391A7C
		[CallerCount(0)]
		public unsafe virtual void RemoveFromTarget(PaletteTarget target, ApplyPalette applyTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(applyTo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPaletteApplicator.NativeMethodInfoPtr_RemoveFromTarget_Public_Abstract_Virtual_New_Void_PaletteTarget_ApplyPalette_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D682 RID: 54914 RVA: 0x003938DC File Offset: 0x00391ADC
		[CallerCount(0)]
		public unsafe virtual void Apply(PaletteTarget target, Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPaletteApplicator.NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Void_PaletteTarget_Palette_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D683 RID: 54915 RVA: 0x0007293B File Offset: 0x00070B3B
		public IPaletteApplicator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04008BDC RID: 35804
		private static readonly IntPtr NativeMethodInfoPtr_SetupForTarget_Public_Abstract_Virtual_New_Void_PaletteTarget_ApplyPalette_0;

		// Token: 0x04008BDD RID: 35805
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromTarget_Public_Abstract_Virtual_New_Void_PaletteTarget_ApplyPalette_0;

		// Token: 0x04008BDE RID: 35806
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Void_PaletteTarget_Palette_0;
	}
}
