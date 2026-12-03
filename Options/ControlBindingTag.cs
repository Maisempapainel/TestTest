using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B2D RID: 2861
	public class ControlBindingTag : ScriptableObject
	{
		// Token: 0x0600EB28 RID: 60200 RVA: 0x003D4F68 File Offset: 0x003D3168
		// Note: this type is marked as 'beforefieldinit'.
		static ControlBindingTag()
		{
			Il2CppClassPointerStore<ControlBindingTag>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "ControlBindingTag");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControlBindingTag>.NativeClassPtr);
			ControlBindingTag.NativeFieldInfoPtr__assetGuid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingTag>.NativeClassPtr, "_assetGuid");
			ControlBindingTag.NativeMethodInfoPtr_get_TagIdentifier_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingTag>.NativeClassPtr, 100692233);
			ControlBindingTag.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingTag>.NativeClassPtr, 100692234);
			ControlBindingTag.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingTag>.NativeClassPtr, 100692235);
			ControlBindingTag.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingTag>.NativeClassPtr, 100692236);
		}

		// Token: 0x17004BB4 RID: 19380
		// (get) Token: 0x0600EB29 RID: 60201 RVA: 0x003D4FFC File Offset: 0x003D31FC
		public unsafe string TagIdentifier
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingTag.NativeMethodInfoPtr_get_TagIdentifier_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600EB2A RID: 60202 RVA: 0x003D5034 File Offset: 0x003D3234
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingTag.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB2B RID: 60203 RVA: 0x003D5068 File Offset: 0x003D3268
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingTag.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB2C RID: 60204 RVA: 0x003D509C File Offset: 0x003D329C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 120974, RefRangeEnd = 120976, XrefRangeStart = 120974, XrefRangeEnd = 120976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ControlBindingTag() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlBindingTag>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingTag.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB2D RID: 60205 RVA: 0x0007EA01 File Offset: 0x0007CC01
		public ControlBindingTag(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BB3 RID: 19379
		// (get) Token: 0x0600EB2E RID: 60206 RVA: 0x003D50D8 File Offset: 0x003D32D8
		// (set) Token: 0x0600EB2F RID: 60207 RVA: 0x0007EA0A File Offset: 0x0007CC0A
		public unsafe string _assetGuid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingTag.NativeFieldInfoPtr__assetGuid);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingTag.NativeFieldInfoPtr__assetGuid), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040098A1 RID: 39073
		private static readonly IntPtr NativeFieldInfoPtr__assetGuid;

		// Token: 0x040098A2 RID: 39074
		private static readonly IntPtr NativeMethodInfoPtr_get_TagIdentifier_Public_get_String_0;

		// Token: 0x040098A3 RID: 39075
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x040098A4 RID: 39076
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x040098A5 RID: 39077
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
