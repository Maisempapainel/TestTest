using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B9B RID: 2971
	[Serializable]
	public sealed class InputActionMapReference : ValueType
	{
		// Token: 0x0600F296 RID: 62102 RVA: 0x003ECD28 File Offset: 0x003EAF28
		// Note: this type is marked as 'beforefieldinit'.
		static InputActionMapReference()
		{
			Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputActionMapReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr);
			InputActionMapReference.NativeFieldInfoPtr__asset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, "_asset");
			InputActionMapReference.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, "_id");
			InputActionMapReference.NativeFieldInfoPtr__Map_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, "<Map>k__BackingField");
			InputActionMapReference.NativeMethodInfoPtr_get_Map_Public_get_InputActionMap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, 100693113);
			InputActionMapReference.NativeMethodInfoPtr_set_Map_Private_set_Void_InputActionMap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, 100693114);
			InputActionMapReference.NativeMethodInfoPtr_op_Implicit_Public_Static_InputActionMap_InputActionMapReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, 100693115);
			InputActionMapReference.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, 100693116);
			InputActionMapReference.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, 100693117);
		}

		// Token: 0x17004E2A RID: 20010
		// (get) Token: 0x0600F297 RID: 62103 RVA: 0x003ECDF8 File Offset: 0x003EAFF8
		// (set) Token: 0x0600F298 RID: 62104 RVA: 0x003ECE3C File Offset: 0x003EB03C
		public unsafe InputActionMap Map
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionMapReference.NativeMethodInfoPtr_get_Map_Public_get_InputActionMap_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputActionMap>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionMapReference.NativeMethodInfoPtr_set_Map_Private_set_Void_InputActionMap_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600F299 RID: 62105 RVA: 0x003ECE84 File Offset: 0x003EB084
		[CallerCount(60)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator InputActionMap(InputActionMapReference mapReference)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(mapReference));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionMapReference.NativeMethodInfoPtr_op_Implicit_Public_Static_InputActionMap_InputActionMapReference_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputActionMap>(intPtr3) : null;
		}

		// Token: 0x0600F29A RID: 62106 RVA: 0x003ECED0 File Offset: 0x003EB0D0
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionMapReference.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F29B RID: 62107 RVA: 0x003ECF08 File Offset: 0x003EB108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310537, XrefRangeEnd = 310540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionMapReference.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F29C RID: 62108 RVA: 0x000826FF File Offset: 0x000808FF
		public InputActionMapReference(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0600F29D RID: 62109 RVA: 0x00082708 File Offset: 0x00080908
		public InputActionMapReference() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr))
		{
		}

		// Token: 0x17004E27 RID: 20007
		// (get) Token: 0x0600F29E RID: 62110 RVA: 0x003ECF40 File Offset: 0x003EB140
		// (set) Token: 0x0600F29F RID: 62111 RVA: 0x0008271A File Offset: 0x0008091A
		public unsafe InputActionAsset _asset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionMapReference.NativeFieldInfoPtr__asset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionMapReference.NativeFieldInfoPtr__asset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E28 RID: 20008
		// (get) Token: 0x0600F2A0 RID: 62112 RVA: 0x003ECF70 File Offset: 0x003EB170
		// (set) Token: 0x0600F2A1 RID: 62113 RVA: 0x00082739 File Offset: 0x00080939
		public unsafe string _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionMapReference.NativeFieldInfoPtr__id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionMapReference.NativeFieldInfoPtr__id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004E29 RID: 20009
		// (get) Token: 0x0600F2A2 RID: 62114 RVA: 0x003ECF98 File Offset: 0x003EB198
		// (set) Token: 0x0600F2A3 RID: 62115 RVA: 0x00082758 File Offset: 0x00080958
		public unsafe InputActionMap _Map_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionMapReference.NativeFieldInfoPtr__Map_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionMap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionMapReference.NativeFieldInfoPtr__Map_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D61 RID: 40289
		private static readonly IntPtr NativeFieldInfoPtr__asset;

		// Token: 0x04009D62 RID: 40290
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x04009D63 RID: 40291
		private static readonly IntPtr NativeFieldInfoPtr__Map_k__BackingField;

		// Token: 0x04009D64 RID: 40292
		private static readonly IntPtr NativeMethodInfoPtr_get_Map_Public_get_InputActionMap_0;

		// Token: 0x04009D65 RID: 40293
		private static readonly IntPtr NativeMethodInfoPtr_set_Map_Private_set_Void_InputActionMap_0;

		// Token: 0x04009D66 RID: 40294
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_InputActionMap_InputActionMapReference_0;

		// Token: 0x04009D67 RID: 40295
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04009D68 RID: 40296
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;
	}
}
