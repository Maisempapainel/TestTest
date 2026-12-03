using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B9D RID: 2973
	public class InputDeviceAssetIconMapping : ScriptableObjectWithRuntimeData
	{
		// Token: 0x0600F2AF RID: 62127 RVA: 0x003ED2A4 File Offset: 0x003EB4A4
		// Note: this type is marked as 'beforefieldinit'.
		static InputDeviceAssetIconMapping()
		{
			Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputDeviceAssetIconMapping");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr);
			InputDeviceAssetIconMapping.NativeFieldInfoPtr__mapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, "_mapping");
			InputDeviceAssetIconMapping.NativeFieldInfoPtr__inputBindingTempList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, "_inputBindingTempList");
			InputDeviceAssetIconMapping.NativeFieldInfoPtr__iconSets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, "_iconSets");
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693125);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_GetIconSetForDevice_Public_IInputIconSet_IInputDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693126);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_HasIconSetForDevice_Public_Boolean_IInputDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693127);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconForAction_Public_IInputIcon_IInputDeviceAsset_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693128);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconsForActions_Public_IEnumerable_1_IInputIcon_IInputDeviceAsset_IEnumerable_1_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693129);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconsForActions_Public_Void_IInputDeviceAsset_List_1_InputAction_List_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693130);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconsForInputBinding_Public_IEnumerable_1_IInputIcon_IInputDeviceAsset_InputBindingSpecifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693131);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconsForInputBinding_Public_Void_IInputDeviceAsset_InputBindingSpecifier_List_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693132);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr_TryInitializeMappings_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693133);
			InputDeviceAssetIconMapping.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, 100693134);
		}

		// Token: 0x0600F2B0 RID: 62128 RVA: 0x003ED3D8 File Offset: 0x003EB5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310555, XrefRangeEnd = 310560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResetRuntimeData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputDeviceAssetIconMapping.NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2B1 RID: 62129 RVA: 0x003ED414 File Offset: 0x003EB614
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 310567, RefRangeEnd = 310580, XrefRangeStart = 310560, XrefRangeEnd = 310567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IInputIconSet GetIconSetForDevice(IInputDeviceAsset deviceAsset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(deviceAsset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr_GetIconSetForDevice_Public_IInputIconSet_IInputDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIconSet>(intPtr3) : null;
		}

		// Token: 0x0600F2B2 RID: 62130 RVA: 0x003ED464 File Offset: 0x003EB664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310580, XrefRangeEnd = 310588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasIconSetForDevice(IInputDeviceAsset deviceAsset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(deviceAsset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr_HasIconSetForDevice_Public_Boolean_IInputDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F2B3 RID: 62131 RVA: 0x003ED4B4 File Offset: 0x003EB6B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310588, XrefRangeEnd = 310597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IInputIcon FindIconForAction(IInputDeviceAsset deviceAsset, InputAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(deviceAsset);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconForAction_Public_IInputIcon_IInputDeviceAsset_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIcon>(intPtr3) : null;
		}

		// Token: 0x0600F2B4 RID: 62132 RVA: 0x003ED518 File Offset: 0x003EB718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310597, XrefRangeEnd = 310631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IInputIcon> FindIconsForActions(IInputDeviceAsset deviceAsset, IEnumerable<InputAction> actions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(deviceAsset);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconsForActions_Public_IEnumerable_1_IInputIcon_IInputDeviceAsset_IEnumerable_1_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IInputIcon>>(intPtr3) : null;
		}

		// Token: 0x0600F2B5 RID: 62133 RVA: 0x003ED57C File Offset: 0x003EB77C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310631, XrefRangeEnd = 310641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindIconsForActions(IInputDeviceAsset deviceAsset, List<InputAction> actions, List<IInputIcon> outResults)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(deviceAsset);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResults);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconsForActions_Public_Void_IInputDeviceAsset_List_1_InputAction_List_1_IInputIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2B6 RID: 62134 RVA: 0x003ED5E4 File Offset: 0x003EB7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310641, XrefRangeEnd = 310661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IInputIcon> FindIconsForInputBinding(IInputDeviceAsset deviceAsset, InputBindingSpecifier inputBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(deviceAsset);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inputBinding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconsForInputBinding_Public_IEnumerable_1_IInputIcon_IInputDeviceAsset_InputBindingSpecifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IInputIcon>>(intPtr3) : null;
		}

		// Token: 0x0600F2B7 RID: 62135 RVA: 0x003ED648 File Offset: 0x003EB848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310694, RefRangeEnd = 310695, XrefRangeStart = 310661, XrefRangeEnd = 310694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindIconsForInputBinding(IInputDeviceAsset deviceAsset, InputBindingSpecifier inputBinding, List<IInputIcon> outResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(deviceAsset);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inputBinding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr_FindIconsForInputBinding_Public_Void_IInputDeviceAsset_InputBindingSpecifier_List_1_IInputIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2B8 RID: 62136 RVA: 0x003ED6B0 File Offset: 0x003EB8B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 310713, RefRangeEnd = 310716, XrefRangeStart = 310695, XrefRangeEnd = 310713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryInitializeMappings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr_TryInitializeMappings_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2B9 RID: 62137 RVA: 0x003ED6E4 File Offset: 0x003EB8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310716, XrefRangeEnd = 310731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputDeviceAssetIconMapping() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2BA RID: 62138 RVA: 0x0008279F File Offset: 0x0008099F
		public InputDeviceAssetIconMapping(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E30 RID: 20016
		// (get) Token: 0x0600F2BB RID: 62139 RVA: 0x003ED720 File Offset: 0x003EB920
		// (set) Token: 0x0600F2BC RID: 62140 RVA: 0x000827A8 File Offset: 0x000809A8
		public unsafe List<InputDeviceAssetIconMapping.MappingEntry> _mapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.NativeFieldInfoPtr__mapping);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<InputDeviceAssetIconMapping.MappingEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.NativeFieldInfoPtr__mapping), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E31 RID: 20017
		// (get) Token: 0x0600F2BD RID: 62141 RVA: 0x003ED750 File Offset: 0x003EB950
		// (set) Token: 0x0600F2BE RID: 62142 RVA: 0x000827C7 File Offset: 0x000809C7
		public unsafe static List<InputBinding> _inputBindingTempList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputDeviceAssetIconMapping.NativeFieldInfoPtr__inputBindingTempList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<InputBinding>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputDeviceAssetIconMapping.NativeFieldInfoPtr__inputBindingTempList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E32 RID: 20018
		// (get) Token: 0x0600F2BF RID: 62143 RVA: 0x003ED778 File Offset: 0x003EB978
		// (set) Token: 0x0600F2C0 RID: 62144 RVA: 0x000827D9 File Offset: 0x000809D9
		public unsafe Dictionary<string, IInputIconSet> _iconSets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.NativeFieldInfoPtr__iconSets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, IInputIconSet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.NativeFieldInfoPtr__iconSets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D71 RID: 40305
		private static readonly IntPtr NativeFieldInfoPtr__mapping;

		// Token: 0x04009D72 RID: 40306
		private static readonly IntPtr NativeFieldInfoPtr__inputBindingTempList;

		// Token: 0x04009D73 RID: 40307
		private static readonly IntPtr NativeFieldInfoPtr__iconSets;

		// Token: 0x04009D74 RID: 40308
		private static readonly IntPtr NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0;

		// Token: 0x04009D75 RID: 40309
		private static readonly IntPtr NativeMethodInfoPtr_GetIconSetForDevice_Public_IInputIconSet_IInputDeviceAsset_0;

		// Token: 0x04009D76 RID: 40310
		private static readonly IntPtr NativeMethodInfoPtr_HasIconSetForDevice_Public_Boolean_IInputDeviceAsset_0;

		// Token: 0x04009D77 RID: 40311
		private static readonly IntPtr NativeMethodInfoPtr_FindIconForAction_Public_IInputIcon_IInputDeviceAsset_InputAction_0;

		// Token: 0x04009D78 RID: 40312
		private static readonly IntPtr NativeMethodInfoPtr_FindIconsForActions_Public_IEnumerable_1_IInputIcon_IInputDeviceAsset_IEnumerable_1_InputAction_0;

		// Token: 0x04009D79 RID: 40313
		private static readonly IntPtr NativeMethodInfoPtr_FindIconsForActions_Public_Void_IInputDeviceAsset_List_1_InputAction_List_1_IInputIcon_0;

		// Token: 0x04009D7A RID: 40314
		private static readonly IntPtr NativeMethodInfoPtr_FindIconsForInputBinding_Public_IEnumerable_1_IInputIcon_IInputDeviceAsset_InputBindingSpecifier_0;

		// Token: 0x04009D7B RID: 40315
		private static readonly IntPtr NativeMethodInfoPtr_FindIconsForInputBinding_Public_Void_IInputDeviceAsset_InputBindingSpecifier_List_1_IInputIcon_0;

		// Token: 0x04009D7C RID: 40316
		private static readonly IntPtr NativeMethodInfoPtr_TryInitializeMappings_Private_Void_0;

		// Token: 0x04009D7D RID: 40317
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001754 RID: 5972
		[Serializable]
		public class MappingEntry : Il2CppSystem.Object
		{
			// Token: 0x06019174 RID: 102772 RVA: 0x005DDCD4 File Offset: 0x005DBED4
			// Note: this type is marked as 'beforefieldinit'.
			static MappingEntry()
			{
				Il2CppClassPointerStore<InputDeviceAssetIconMapping.MappingEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, "MappingEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceAssetIconMapping.MappingEntry>.NativeClassPtr);
				InputDeviceAssetIconMapping.MappingEntry.NativeFieldInfoPtr_Asset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping.MappingEntry>.NativeClassPtr, "Asset");
				InputDeviceAssetIconMapping.MappingEntry.NativeFieldInfoPtr_IconSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping.MappingEntry>.NativeClassPtr, "IconSet");
				InputDeviceAssetIconMapping.MappingEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping.MappingEntry>.NativeClassPtr, 100693136);
			}

			// Token: 0x06019175 RID: 102773 RVA: 0x005DDD3C File Offset: 0x005DBF3C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MappingEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceAssetIconMapping.MappingEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.MappingEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019176 RID: 102774 RVA: 0x000D1E74 File Offset: 0x000D0074
			public MappingEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008080 RID: 32896
			// (get) Token: 0x06019177 RID: 102775 RVA: 0x005DDD78 File Offset: 0x005DBF78
			// (set) Token: 0x06019178 RID: 102776 RVA: 0x000D1E7D File Offset: 0x000D007D
			public unsafe InputDeviceAsset Asset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.MappingEntry.NativeFieldInfoPtr_Asset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.MappingEntry.NativeFieldInfoPtr_Asset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008081 RID: 32897
			// (get) Token: 0x06019179 RID: 102777 RVA: 0x005DDDA8 File Offset: 0x005DBFA8
			// (set) Token: 0x0601917A RID: 102778 RVA: 0x000D1E9C File Offset: 0x000D009C
			public unsafe ScriptableObject IconSet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.MappingEntry.NativeFieldInfoPtr_IconSet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.MappingEntry.NativeFieldInfoPtr_IconSet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401037A RID: 66426
			private static readonly IntPtr NativeFieldInfoPtr_Asset;

			// Token: 0x0401037B RID: 66427
			private static readonly IntPtr NativeFieldInfoPtr_IconSet;

			// Token: 0x0401037C RID: 66428
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001755 RID: 5973
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputDeviceAssetIconMapping+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601917B RID: 102779 RVA: 0x005DDDD8 File Offset: 0x005DBFD8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c>.NativeClassPtr);
				InputDeviceAssetIconMapping.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c>.NativeClassPtr, "<>9");
				InputDeviceAssetIconMapping.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c>.NativeClassPtr, "<>9__8_0");
				InputDeviceAssetIconMapping.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c>.NativeClassPtr, 100693138);
				InputDeviceAssetIconMapping.__c.NativeMethodInfoPtr__FindIconsForActions_b__8_0_Internal_Boolean_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c>.NativeClassPtr, 100693139);
			}

			// Token: 0x0601917C RID: 102780 RVA: 0x005DDE54 File Offset: 0x005DC054
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601917D RID: 102781 RVA: 0x005DDE90 File Offset: 0x005DC090
			[CallerCount(0)]
			public unsafe bool _FindIconsForActions_b__8_0(InputAction action)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.__c.NativeMethodInfoPtr__FindIconsForActions_b__8_0_Internal_Boolean_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601917E RID: 102782 RVA: 0x000D1EBB File Offset: 0x000D00BB
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008082 RID: 32898
			// (get) Token: 0x0601917F RID: 102783 RVA: 0x005DDEE0 File Offset: 0x005DC0E0
			// (set) Token: 0x06019180 RID: 102784 RVA: 0x000D1EC4 File Offset: 0x000D00C4
			public unsafe static InputDeviceAssetIconMapping.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputDeviceAssetIconMapping.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceAssetIconMapping.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputDeviceAssetIconMapping.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008083 RID: 32899
			// (get) Token: 0x06019181 RID: 102785 RVA: 0x005DDF08 File Offset: 0x005DC108
			// (set) Token: 0x06019182 RID: 102786 RVA: 0x000D1ED6 File Offset: 0x000D00D6
			public unsafe static Func<InputAction, bool> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputDeviceAssetIconMapping.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<InputAction, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputDeviceAssetIconMapping.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401037D RID: 66429
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401037E RID: 66430
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0401037F RID: 66431
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010380 RID: 66432
			private static readonly IntPtr NativeMethodInfoPtr__FindIconsForActions_b__8_0_Internal_Boolean_InputAction_0;
		}

		// Token: 0x02001756 RID: 5974
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputDeviceAssetIconMapping+<>c__DisplayClass10_0")]
		public sealed class __c__DisplayClass10_0 : Il2CppSystem.Object
		{
			// Token: 0x06019183 RID: 102787 RVA: 0x005DDF30 File Offset: 0x005DC130
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_0()
			{
				Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass10_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass10_0>.NativeClassPtr);
				InputDeviceAssetIconMapping.__c__DisplayClass10_0.NativeFieldInfoPtr_iconSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass10_0>.NativeClassPtr, "iconSet");
				InputDeviceAssetIconMapping.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass10_0>.NativeClassPtr, 100693140);
				InputDeviceAssetIconMapping.__c__DisplayClass10_0.NativeMethodInfoPtr__FindIconsForInputBinding_b__0_Internal_IInputIcon_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass10_0>.NativeClassPtr, 100693141);
			}

			// Token: 0x06019184 RID: 102788 RVA: 0x005DDF98 File Offset: 0x005DC198
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass10_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019185 RID: 102789 RVA: 0x005DDFD4 File Offset: 0x005DC1D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310548, XrefRangeEnd = 310551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IInputIcon _FindIconsForInputBinding_b__0(InputBinding binding)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.__c__DisplayClass10_0.NativeMethodInfoPtr__FindIconsForInputBinding_b__0_Internal_IInputIcon_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIcon>(intPtr3) : null;
			}

			// Token: 0x06019186 RID: 102790 RVA: 0x000D1EE8 File Offset: 0x000D00E8
			public __c__DisplayClass10_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008084 RID: 32900
			// (get) Token: 0x06019187 RID: 102791 RVA: 0x005DE02C File Offset: 0x005DC22C
			// (set) Token: 0x06019188 RID: 102792 RVA: 0x000D1EF1 File Offset: 0x000D00F1
			public unsafe IInputIconSet iconSet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.__c__DisplayClass10_0.NativeFieldInfoPtr_iconSet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInputIconSet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.__c__DisplayClass10_0.NativeFieldInfoPtr_iconSet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010381 RID: 66433
			private static readonly IntPtr NativeFieldInfoPtr_iconSet;

			// Token: 0x04010382 RID: 66434
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010383 RID: 66435
			private static readonly IntPtr NativeMethodInfoPtr__FindIconsForInputBinding_b__0_Internal_IInputIcon_InputBinding_0;
		}

		// Token: 0x02001757 RID: 5975
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputDeviceAssetIconMapping+<>c__DisplayClass8_0")]
		public sealed class __c__DisplayClass8_0 : Il2CppSystem.Object
		{
			// Token: 0x06019189 RID: 102793 RVA: 0x005DE05C File Offset: 0x005DC25C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass8_0()
			{
				Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass8_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDeviceAssetIconMapping>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass8_0>.NativeClassPtr);
				InputDeviceAssetIconMapping.__c__DisplayClass8_0.NativeFieldInfoPtr_iconSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass8_0>.NativeClassPtr, "iconSet");
				InputDeviceAssetIconMapping.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass8_0>.NativeClassPtr, 100693142);
				InputDeviceAssetIconMapping.__c__DisplayClass8_0.NativeMethodInfoPtr__FindIconsForActions_b__1_Internal_IEnumerable_1_IInputIcon_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass8_0>.NativeClassPtr, 100693143);
			}

			// Token: 0x0601918A RID: 102794 RVA: 0x005DE0C4 File Offset: 0x005DC2C4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass8_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceAssetIconMapping.__c__DisplayClass8_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601918B RID: 102795 RVA: 0x005DE100 File Offset: 0x005DC300
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310551, XrefRangeEnd = 310555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<IInputIcon> _FindIconsForActions_b__1(InputAction action)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAssetIconMapping.__c__DisplayClass8_0.NativeMethodInfoPtr__FindIconsForActions_b__1_Internal_IEnumerable_1_IInputIcon_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IInputIcon>>(intPtr3) : null;
			}

			// Token: 0x0601918C RID: 102796 RVA: 0x000D1F10 File Offset: 0x000D0110
			public __c__DisplayClass8_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008085 RID: 32901
			// (get) Token: 0x0601918D RID: 102797 RVA: 0x005DE150 File Offset: 0x005DC350
			// (set) Token: 0x0601918E RID: 102798 RVA: 0x000D1F19 File Offset: 0x000D0119
			public unsafe IInputIconSet iconSet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.__c__DisplayClass8_0.NativeFieldInfoPtr_iconSet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInputIconSet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAssetIconMapping.__c__DisplayClass8_0.NativeFieldInfoPtr_iconSet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010384 RID: 66436
			private static readonly IntPtr NativeFieldInfoPtr_iconSet;

			// Token: 0x04010385 RID: 66437
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010386 RID: 66438
			private static readonly IntPtr NativeMethodInfoPtr__FindIconsForActions_b__1_Internal_IEnumerable_1_IInputIcon_InputAction_0;
		}
	}
}
