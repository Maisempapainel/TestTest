using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B3C RID: 2876
	public class ResolutionOptionsDefinition : PresetOptionsItemDefinition
	{
		// Token: 0x0600EC20 RID: 60448 RVA: 0x003D8744 File Offset: 0x003D6944
		// Note: this type is marked as 'beforefieldinit'.
		static ResolutionOptionsDefinition()
		{
			Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "ResolutionOptionsDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr);
			ResolutionOptionsDefinition.NativeFieldInfoPtr__minWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, "_minWidth");
			ResolutionOptionsDefinition.NativeFieldInfoPtr__minHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, "_minHeight");
			ResolutionOptionsDefinition.NativeFieldInfoPtr__displayFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, "_displayFormat");
			ResolutionOptionsDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692392);
			ResolutionOptionsDefinition.NativeMethodInfoPtr_GetValidResolutions_Private_IEnumerable_1_ScreenResolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692393);
			ResolutionOptionsDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692394);
			ResolutionOptionsDefinition.NativeMethodInfoPtr_GetLabelForResolution_Private_LocalizedString_ScreenResolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692395);
			ResolutionOptionsDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692396);
			ResolutionOptionsDefinition.NativeMethodInfoPtr_get_Cacheable_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692397);
			ResolutionOptionsDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692398);
			ResolutionOptionsDefinition.NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Private_OptionPreset_ScreenResolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692399);
			ResolutionOptionsDefinition.NativeMethodInfoPtr__GetValidResolutions_b__5_0_Private_Boolean_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, 100692400);
		}

		// Token: 0x0600EC21 RID: 60449 RVA: 0x003D8864 File Offset: 0x003D6A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305265, XrefRangeEnd = 305279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionPresetSet GetOptionsPresets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResolutionOptionsDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet>(intPtr3) : null;
		}

		// Token: 0x0600EC22 RID: 60450 RVA: 0x003D88B0 File Offset: 0x003D6AB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 305310, RefRangeEnd = 305313, XrefRangeStart = 305279, XrefRangeEnd = 305310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<ResolutionOptionsDefinition.ScreenResolution> GetValidResolutions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolutionOptionsDefinition.NativeMethodInfoPtr_GetValidResolutions_Private_IEnumerable_1_ScreenResolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ResolutionOptionsDefinition.ScreenResolution>>(intPtr3) : null;
		}

		// Token: 0x0600EC23 RID: 60451 RVA: 0x003D88F0 File Offset: 0x003D6AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305313, XrefRangeEnd = 305317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetDefaultPresetIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResolutionOptionsDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC24 RID: 60452 RVA: 0x003D8938 File Offset: 0x003D6B38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305341, RefRangeEnd = 305342, XrefRangeStart = 305317, XrefRangeEnd = 305341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedString GetLabelForResolution(ResolutionOptionsDefinition.ScreenResolution resolution)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref resolution;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolutionOptionsDefinition.NativeMethodInfoPtr_GetLabelForResolution_Private_LocalizedString_ScreenResolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600EC25 RID: 60453 RVA: 0x003D8984 File Offset: 0x003D6B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305342, XrefRangeEnd = 305353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyPresetSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResolutionOptionsDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004C05 RID: 19461
		// (get) Token: 0x0600EC26 RID: 60454 RVA: 0x003D89D0 File Offset: 0x003D6BD0
		public unsafe override bool Cacheable
		{
			[CallerCount(228)]
			[CachedScanResults(RefRangeStart = 39905, RefRangeEnd = 40133, XrefRangeStart = 39905, XrefRangeEnd = 40133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResolutionOptionsDefinition.NativeMethodInfoPtr_get_Cacheable_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600EC27 RID: 60455 RVA: 0x003D8A18 File Offset: 0x003D6C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305353, XrefRangeEnd = 305354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResolutionOptionsDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolutionOptionsDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC28 RID: 60456 RVA: 0x003D8A54 File Offset: 0x003D6C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305354, XrefRangeEnd = 305369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionPresetSet.OptionPreset _GetOptionsPresets_b__4_0(ResolutionOptionsDefinition.ScreenResolution resolution)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref resolution;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolutionOptionsDefinition.NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Private_OptionPreset_ScreenResolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet.OptionPreset>(intPtr3) : null;
		}

		// Token: 0x0600EC29 RID: 60457 RVA: 0x003D8AA0 File Offset: 0x003D6CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305369, XrefRangeEnd = 305370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _GetValidResolutions_b__5_0(Resolution resolution)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref resolution;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolutionOptionsDefinition.NativeMethodInfoPtr__GetValidResolutions_b__5_0_Private_Boolean_Resolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC2A RID: 60458 RVA: 0x0007F029 File Offset: 0x0007D229
		public ResolutionOptionsDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C02 RID: 19458
		// (get) Token: 0x0600EC2B RID: 60459 RVA: 0x003D8AEC File Offset: 0x003D6CEC
		// (set) Token: 0x0600EC2C RID: 60460 RVA: 0x0007F032 File Offset: 0x0007D232
		public unsafe int _minWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolutionOptionsDefinition.NativeFieldInfoPtr__minWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolutionOptionsDefinition.NativeFieldInfoPtr__minWidth)) = value;
			}
		}

		// Token: 0x17004C03 RID: 19459
		// (get) Token: 0x0600EC2D RID: 60461 RVA: 0x003D8B14 File Offset: 0x003D6D14
		// (set) Token: 0x0600EC2E RID: 60462 RVA: 0x0007F04D File Offset: 0x0007D24D
		public unsafe int _minHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolutionOptionsDefinition.NativeFieldInfoPtr__minHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolutionOptionsDefinition.NativeFieldInfoPtr__minHeight)) = value;
			}
		}

		// Token: 0x17004C04 RID: 19460
		// (get) Token: 0x0600EC2F RID: 60463 RVA: 0x003D8B3C File Offset: 0x003D6D3C
		// (set) Token: 0x0600EC30 RID: 60464 RVA: 0x0007F068 File Offset: 0x0007D268
		public unsafe LocalizedString _displayFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolutionOptionsDefinition.NativeFieldInfoPtr__displayFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolutionOptionsDefinition.NativeFieldInfoPtr__displayFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400994A RID: 39242
		private static readonly IntPtr NativeFieldInfoPtr__minWidth;

		// Token: 0x0400994B RID: 39243
		private static readonly IntPtr NativeFieldInfoPtr__minHeight;

		// Token: 0x0400994C RID: 39244
		private static readonly IntPtr NativeFieldInfoPtr__displayFormat;

		// Token: 0x0400994D RID: 39245
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0;

		// Token: 0x0400994E RID: 39246
		private static readonly IntPtr NativeMethodInfoPtr_GetValidResolutions_Private_IEnumerable_1_ScreenResolution_0;

		// Token: 0x0400994F RID: 39247
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0;

		// Token: 0x04009950 RID: 39248
		private static readonly IntPtr NativeMethodInfoPtr_GetLabelForResolution_Private_LocalizedString_ScreenResolution_0;

		// Token: 0x04009951 RID: 39249
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0;

		// Token: 0x04009952 RID: 39250
		private static readonly IntPtr NativeMethodInfoPtr_get_Cacheable_Public_Virtual_get_Boolean_0;

		// Token: 0x04009953 RID: 39251
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009954 RID: 39252
		private static readonly IntPtr NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Private_OptionPreset_ScreenResolution_0;

		// Token: 0x04009955 RID: 39253
		private static readonly IntPtr NativeMethodInfoPtr__GetValidResolutions_b__5_0_Private_Boolean_Resolution_0;

		// Token: 0x02001722 RID: 5922
		[StructLayout(LayoutKind.Explicit)]
		public struct ScreenResolution
		{
			// Token: 0x06018FA3 RID: 102307 RVA: 0x005D8E04 File Offset: 0x005D7004
			// Note: this type is marked as 'beforefieldinit'.
			static ScreenResolution()
			{
				Il2CppClassPointerStore<ResolutionOptionsDefinition.ScreenResolution>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, "ScreenResolution");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResolutionOptionsDefinition.ScreenResolution>.NativeClassPtr);
				ResolutionOptionsDefinition.ScreenResolution.NativeFieldInfoPtr_Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolutionOptionsDefinition.ScreenResolution>.NativeClassPtr, "Width");
				ResolutionOptionsDefinition.ScreenResolution.NativeFieldInfoPtr_Height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolutionOptionsDefinition.ScreenResolution>.NativeClassPtr, "Height");
			}

			// Token: 0x06018FA4 RID: 102308 RVA: 0x000D0EC7 File Offset: 0x000CF0C7
			public Il2CppSystem.Object BoxIl2CppObject()
			{
				return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ResolutionOptionsDefinition.ScreenResolution>.NativeClassPtr, ref this));
			}

			// Token: 0x04010270 RID: 66160
			private static readonly IntPtr NativeFieldInfoPtr_Width;

			// Token: 0x04010271 RID: 66161
			private static readonly IntPtr NativeFieldInfoPtr_Height;

			// Token: 0x04010272 RID: 66162
			[FieldOffset(0)]
			public int Width;

			// Token: 0x04010273 RID: 66163
			[FieldOffset(4)]
			public int Height;
		}

		// Token: 0x02001723 RID: 5923
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.ResolutionOptionsDefinition+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06018FA5 RID: 102309 RVA: 0x005D8E58 File Offset: 0x005D7058
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ResolutionOptionsDefinition.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResolutionOptionsDefinition>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResolutionOptionsDefinition.__c>.NativeClassPtr);
				ResolutionOptionsDefinition.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolutionOptionsDefinition.__c>.NativeClassPtr, "<>9");
				ResolutionOptionsDefinition.__c.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolutionOptionsDefinition.__c>.NativeClassPtr, "<>9__5_1");
				ResolutionOptionsDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition.__c>.NativeClassPtr, 100692402);
				ResolutionOptionsDefinition.__c.NativeMethodInfoPtr__GetValidResolutions_b__5_1_Internal_ScreenResolution_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolutionOptionsDefinition.__c>.NativeClassPtr, 100692403);
			}

			// Token: 0x06018FA6 RID: 102310 RVA: 0x005D8ED4 File Offset: 0x005D70D4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResolutionOptionsDefinition.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolutionOptionsDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FA7 RID: 102311 RVA: 0x005D8F10 File Offset: 0x005D7110
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305263, XrefRangeEnd = 305265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResolutionOptionsDefinition.ScreenResolution _GetValidResolutions_b__5_1(Resolution resolution)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref resolution;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolutionOptionsDefinition.__c.NativeMethodInfoPtr__GetValidResolutions_b__5_1_Internal_ScreenResolution_Resolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018FA8 RID: 102312 RVA: 0x000D0ED9 File Offset: 0x000CF0D9
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FF8 RID: 32760
			// (get) Token: 0x06018FA9 RID: 102313 RVA: 0x005D8F5C File Offset: 0x005D715C
			// (set) Token: 0x06018FAA RID: 102314 RVA: 0x000D0EE2 File Offset: 0x000CF0E2
			public unsafe static ResolutionOptionsDefinition.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResolutionOptionsDefinition.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResolutionOptionsDefinition.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResolutionOptionsDefinition.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FF9 RID: 32761
			// (get) Token: 0x06018FAB RID: 102315 RVA: 0x005D8F84 File Offset: 0x005D7184
			// (set) Token: 0x06018FAC RID: 102316 RVA: 0x000D0EF4 File Offset: 0x000CF0F4
			public unsafe static Func<Resolution, ResolutionOptionsDefinition.ScreenResolution> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResolutionOptionsDefinition.__c.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Resolution, ResolutionOptionsDefinition.ScreenResolution>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResolutionOptionsDefinition.__c.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010274 RID: 66164
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010275 RID: 66165
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x04010276 RID: 66166
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010277 RID: 66167
			private static readonly IntPtr NativeMethodInfoPtr__GetValidResolutions_b__5_1_Internal_ScreenResolution_Resolution_0;
		}
	}
}
