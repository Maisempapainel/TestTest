using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000454 RID: 1108
	public class WorldSwitchDefinition : ScriptableObject
	{
		// Token: 0x0600602D RID: 24621 RVA: 0x0020FD10 File Offset: 0x0020DF10
		// Note: this type is marked as 'beforefieldinit'.
		static WorldSwitchDefinition()
		{
			Il2CppClassPointerStore<WorldSwitchDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "WorldSwitchDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldSwitchDefinition>.NativeClassPtr);
			WorldSwitchDefinition.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldSwitchDefinition>.NativeClassPtr, "ID");
			WorldSwitchDefinition.NativeFieldInfoPtr_InitState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldSwitchDefinition>.NativeClassPtr, "InitState");
			WorldSwitchDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchDefinition>.NativeClassPtr, 100675704);
			WorldSwitchDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchDefinition>.NativeClassPtr, 100675705);
		}

		// Token: 0x17001EE0 RID: 7904
		// (get) Token: 0x0600602E RID: 24622 RVA: 0x0020FD90 File Offset: 0x0020DF90
		public unsafe virtual string ReferenceId
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600602F RID: 24623 RVA: 0x0020FDC8 File Offset: 0x0020DFC8
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldSwitchDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldSwitchDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006030 RID: 24624 RVA: 0x000346CC File Offset: 0x000328CC
		public WorldSwitchDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001EDE RID: 7902
		// (get) Token: 0x06006031 RID: 24625 RVA: 0x0020FE04 File Offset: 0x0020E004
		// (set) Token: 0x06006032 RID: 24626 RVA: 0x000346D5 File Offset: 0x000328D5
		public unsafe string ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchDefinition.NativeFieldInfoPtr_ID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchDefinition.NativeFieldInfoPtr_ID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001EDF RID: 7903
		// (get) Token: 0x06006033 RID: 24627 RVA: 0x0020FE2C File Offset: 0x0020E02C
		// (set) Token: 0x06006034 RID: 24628 RVA: 0x000346F4 File Offset: 0x000328F4
		public unsafe SwitchHandler.State InitState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchDefinition.NativeFieldInfoPtr_InitState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchDefinition.NativeFieldInfoPtr_InitState)) = value;
			}
		}

		// Token: 0x04003ED0 RID: 16080
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x04003ED1 RID: 16081
		private static readonly IntPtr NativeFieldInfoPtr_InitState;

		// Token: 0x04003ED2 RID: 16082
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04003ED3 RID: 16083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
