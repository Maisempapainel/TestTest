using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A72 RID: 2674
	public class BindingV01 : PersistedDataSet
	{
		// Token: 0x0600D9AE RID: 55726 RVA: 0x0039DBB0 File Offset: 0x0039BDB0
		// Note: this type is marked as 'beforefieldinit'.
		static BindingV01()
		{
			Il2CppClassPointerStore<BindingV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "BindingV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingV01>.NativeClassPtr);
			BindingV01.NativeFieldInfoPtr_Action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, "Action");
			BindingV01.NativeFieldInfoPtr_PrimKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, "PrimKey");
			BindingV01.NativeFieldInfoPtr_PrimMouse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, "PrimMouse");
			BindingV01.NativeFieldInfoPtr_SecKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, "SecKey");
			BindingV01.NativeFieldInfoPtr_SecMouse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, "SecMouse");
			BindingV01.NativeFieldInfoPtr_Gamepad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, "Gamepad");
			BindingV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, 100689471);
			BindingV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, 100689472);
			BindingV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, 100689473);
			BindingV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, 100689474);
			BindingV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_BindingV01_BindingV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, 100689475);
			BindingV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingV01>.NativeClassPtr, 100689476);
		}

		// Token: 0x170044FE RID: 17662
		// (get) Token: 0x0600D9AF RID: 55727 RVA: 0x0039DCD0 File Offset: 0x0039BED0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262172, XrefRangeEnd = 262174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170044FF RID: 17663
		// (get) Token: 0x0600D9B0 RID: 55728 RVA: 0x0039DD14 File Offset: 0x0039BF14
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D9B1 RID: 55729 RVA: 0x0039DD5C File Offset: 0x0039BF5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262174, XrefRangeEnd = 262175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9B2 RID: 55730 RVA: 0x0039DDAC File Offset: 0x0039BFAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262175, XrefRangeEnd = 262176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9B3 RID: 55731 RVA: 0x0039DDFC File Offset: 0x0039BFFC
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(BindingV01 expected, BindingV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_BindingV01_BindingV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9B4 RID: 55732 RVA: 0x0039DE44 File Offset: 0x0039C044
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindingV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9B5 RID: 55733 RVA: 0x00074426 File Offset: 0x00072626
		public BindingV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170044F8 RID: 17656
		// (get) Token: 0x0600D9B6 RID: 55734 RVA: 0x0039DE80 File Offset: 0x0039C080
		// (set) Token: 0x0600D9B7 RID: 55735 RVA: 0x0007442F File Offset: 0x0007262F
		public unsafe string Action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_Action);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_Action), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170044F9 RID: 17657
		// (get) Token: 0x0600D9B8 RID: 55736 RVA: 0x0039DEA8 File Offset: 0x0039C0A8
		// (set) Token: 0x0600D9B9 RID: 55737 RVA: 0x0007444E File Offset: 0x0007264E
		public unsafe int PrimKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_PrimKey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_PrimKey)) = value;
			}
		}

		// Token: 0x170044FA RID: 17658
		// (get) Token: 0x0600D9BA RID: 55738 RVA: 0x0039DED0 File Offset: 0x0039C0D0
		// (set) Token: 0x0600D9BB RID: 55739 RVA: 0x00074469 File Offset: 0x00072669
		public unsafe int PrimMouse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_PrimMouse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_PrimMouse)) = value;
			}
		}

		// Token: 0x170044FB RID: 17659
		// (get) Token: 0x0600D9BC RID: 55740 RVA: 0x0039DEF8 File Offset: 0x0039C0F8
		// (set) Token: 0x0600D9BD RID: 55741 RVA: 0x00074484 File Offset: 0x00072684
		public unsafe int SecKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_SecKey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_SecKey)) = value;
			}
		}

		// Token: 0x170044FC RID: 17660
		// (get) Token: 0x0600D9BE RID: 55742 RVA: 0x0039DF20 File Offset: 0x0039C120
		// (set) Token: 0x0600D9BF RID: 55743 RVA: 0x0007449F File Offset: 0x0007269F
		public unsafe int SecMouse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_SecMouse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_SecMouse)) = value;
			}
		}

		// Token: 0x170044FD RID: 17661
		// (get) Token: 0x0600D9C0 RID: 55744 RVA: 0x0039DF48 File Offset: 0x0039C148
		// (set) Token: 0x0600D9C1 RID: 55745 RVA: 0x000744BA File Offset: 0x000726BA
		public unsafe int Gamepad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_Gamepad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingV01.NativeFieldInfoPtr_Gamepad)) = value;
			}
		}

		// Token: 0x04008DE0 RID: 36320
		private static readonly IntPtr NativeFieldInfoPtr_Action;

		// Token: 0x04008DE1 RID: 36321
		private static readonly IntPtr NativeFieldInfoPtr_PrimKey;

		// Token: 0x04008DE2 RID: 36322
		private static readonly IntPtr NativeFieldInfoPtr_PrimMouse;

		// Token: 0x04008DE3 RID: 36323
		private static readonly IntPtr NativeFieldInfoPtr_SecKey;

		// Token: 0x04008DE4 RID: 36324
		private static readonly IntPtr NativeFieldInfoPtr_SecMouse;

		// Token: 0x04008DE5 RID: 36325
		private static readonly IntPtr NativeFieldInfoPtr_Gamepad;

		// Token: 0x04008DE6 RID: 36326
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008DE7 RID: 36327
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008DE8 RID: 36328
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008DE9 RID: 36329
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008DEA RID: 36330
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_BindingV01_BindingV01_0;

		// Token: 0x04008DEB RID: 36331
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
