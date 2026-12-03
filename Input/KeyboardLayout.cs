using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BAA RID: 2986
	public class KeyboardLayout : ScriptableObject
	{
		// Token: 0x0600F42A RID: 62506 RVA: 0x003F29A8 File Offset: 0x003F0BA8
		// Note: this type is marked as 'beforefieldinit'.
		static KeyboardLayout()
		{
			Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "KeyboardLayout");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr);
			KeyboardLayout.NativeFieldInfoPtr_KEY_LIST_PROPERTY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "KEY_LIST_PROPERTY");
			KeyboardLayout.NativeFieldInfoPtr_PLATFORM_ALIAS_PROPERTY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "PLATFORM_ALIAS_PROPERTY");
			KeyboardLayout.NativeFieldInfoPtr__platformAliases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "_platformAliases");
			KeyboardLayout.NativeFieldInfoPtr__fullKeyNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "_fullKeyNames");
			KeyboardLayout.NativeFieldInfoPtr__requiredFontLocale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "_requiredFontLocale");
			KeyboardLayout.NativeFieldInfoPtr__keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "_keys");
			KeyboardLayout.NativeFieldInfoPtr__uniqueCharactersInKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "_uniqueCharactersInKeys");
			KeyboardLayout.NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Virtual_Final_New_get_IEnumerable_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, 100693362);
			KeyboardLayout.NativeMethodInfoPtr_get_Keys_Public_get_Il2CppReferenceArray_1_KeyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, 100693363);
			KeyboardLayout.NativeMethodInfoPtr_get_RequiredFontLocale_Public_get_Locale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, 100693364);
			KeyboardLayout.NativeMethodInfoPtr_IsLayoutAlias_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, 100693365);
			KeyboardLayout.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, 100693366);
			KeyboardLayout.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, 100693367);
			KeyboardLayout.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, 100693368);
		}

		// Token: 0x17004EA2 RID: 20130
		// (get) Token: 0x0600F42B RID: 62507 RVA: 0x003F2AF0 File Offset: 0x003F0CF0
		public unsafe virtual IEnumerable<char> UniqueCharactersInKeyNames
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Virtual_Final_New_get_IEnumerable_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<char>>(intPtr3) : null;
			}
		}

		// Token: 0x17004EA3 RID: 20131
		// (get) Token: 0x0600F42C RID: 62508 RVA: 0x003F2B30 File Offset: 0x003F0D30
		public unsafe Il2CppReferenceArray<KeyboardLayout.KeyInfo> Keys
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.NativeMethodInfoPtr_get_Keys_Public_get_Il2CppReferenceArray_1_KeyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeyboardLayout.KeyInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x17004EA4 RID: 20132
		// (get) Token: 0x0600F42D RID: 62509 RVA: 0x003F2B70 File Offset: 0x003F0D70
		public unsafe Locale RequiredFontLocale
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.NativeMethodInfoPtr_get_RequiredFontLocale_Public_get_Locale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Locale>(intPtr3) : null;
			}
		}

		// Token: 0x0600F42E RID: 62510 RVA: 0x003F2BB0 File Offset: 0x003F0DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312778, XrefRangeEnd = 312793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLayoutAlias(string layoutName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(layoutName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.NativeMethodInfoPtr_IsLayoutAlias_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F42F RID: 62511 RVA: 0x003F2C00 File Offset: 0x003F0E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312793, XrefRangeEnd = 312818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F430 RID: 62512 RVA: 0x003F2C34 File Offset: 0x003F0E34
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F431 RID: 62513 RVA: 0x003F2C68 File Offset: 0x003F0E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312818, XrefRangeEnd = 312836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardLayout() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F432 RID: 62514 RVA: 0x00083212 File Offset: 0x00081412
		public KeyboardLayout(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E9B RID: 20123
		// (get) Token: 0x0600F433 RID: 62515 RVA: 0x003F2CA4 File Offset: 0x003F0EA4
		// (set) Token: 0x0600F434 RID: 62516 RVA: 0x0008321B File Offset: 0x0008141B
		public unsafe static string KEY_LIST_PROPERTY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KeyboardLayout.NativeFieldInfoPtr_KEY_LIST_PROPERTY, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyboardLayout.NativeFieldInfoPtr_KEY_LIST_PROPERTY, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004E9C RID: 20124
		// (get) Token: 0x0600F435 RID: 62517 RVA: 0x003F2CC4 File Offset: 0x003F0EC4
		// (set) Token: 0x0600F436 RID: 62518 RVA: 0x0008322D File Offset: 0x0008142D
		public unsafe static string PLATFORM_ALIAS_PROPERTY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KeyboardLayout.NativeFieldInfoPtr_PLATFORM_ALIAS_PROPERTY, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyboardLayout.NativeFieldInfoPtr_PLATFORM_ALIAS_PROPERTY, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004E9D RID: 20125
		// (get) Token: 0x0600F437 RID: 62519 RVA: 0x003F2CE4 File Offset: 0x003F0EE4
		// (set) Token: 0x0600F438 RID: 62520 RVA: 0x0008323F File Offset: 0x0008143F
		public unsafe Il2CppReferenceArray<KeyboardLayout.PlatformAlias> _platformAliases
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__platformAliases);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeyboardLayout.PlatformAlias>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__platformAliases), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E9E RID: 20126
		// (get) Token: 0x0600F439 RID: 62521 RVA: 0x003F2D14 File Offset: 0x003F0F14
		// (set) Token: 0x0600F43A RID: 62522 RVA: 0x0008325E File Offset: 0x0008145E
		public unsafe Il2CppStringArray _fullKeyNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__fullKeyNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__fullKeyNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E9F RID: 20127
		// (get) Token: 0x0600F43B RID: 62523 RVA: 0x003F2D44 File Offset: 0x003F0F44
		// (set) Token: 0x0600F43C RID: 62524 RVA: 0x0008327D File Offset: 0x0008147D
		public unsafe Locale _requiredFontLocale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__requiredFontLocale);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Locale>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__requiredFontLocale), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004EA0 RID: 20128
		// (get) Token: 0x0600F43D RID: 62525 RVA: 0x003F2D74 File Offset: 0x003F0F74
		// (set) Token: 0x0600F43E RID: 62526 RVA: 0x0008329C File Offset: 0x0008149C
		public unsafe Il2CppReferenceArray<KeyboardLayout.KeyInfo> _keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__keys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeyboardLayout.KeyInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__keys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004EA1 RID: 20129
		// (get) Token: 0x0600F43F RID: 62527 RVA: 0x003F2DA4 File Offset: 0x003F0FA4
		// (set) Token: 0x0600F440 RID: 62528 RVA: 0x000832BB File Offset: 0x000814BB
		public unsafe string _uniqueCharactersInKeys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__uniqueCharactersInKeys);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.NativeFieldInfoPtr__uniqueCharactersInKeys), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04009E86 RID: 40582
		private static readonly IntPtr NativeFieldInfoPtr_KEY_LIST_PROPERTY;

		// Token: 0x04009E87 RID: 40583
		private static readonly IntPtr NativeFieldInfoPtr_PLATFORM_ALIAS_PROPERTY;

		// Token: 0x04009E88 RID: 40584
		private static readonly IntPtr NativeFieldInfoPtr__platformAliases;

		// Token: 0x04009E89 RID: 40585
		private static readonly IntPtr NativeFieldInfoPtr__fullKeyNames;

		// Token: 0x04009E8A RID: 40586
		private static readonly IntPtr NativeFieldInfoPtr__requiredFontLocale;

		// Token: 0x04009E8B RID: 40587
		private static readonly IntPtr NativeFieldInfoPtr__keys;

		// Token: 0x04009E8C RID: 40588
		private static readonly IntPtr NativeFieldInfoPtr__uniqueCharactersInKeys;

		// Token: 0x04009E8D RID: 40589
		private static readonly IntPtr NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Virtual_Final_New_get_IEnumerable_1_Char_0;

		// Token: 0x04009E8E RID: 40590
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_get_Il2CppReferenceArray_1_KeyInfo_0;

		// Token: 0x04009E8F RID: 40591
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiredFontLocale_Public_get_Locale_0;

		// Token: 0x04009E90 RID: 40592
		private static readonly IntPtr NativeMethodInfoPtr_IsLayoutAlias_Public_Boolean_String_0;

		// Token: 0x04009E91 RID: 40593
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04009E92 RID: 40594
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04009E93 RID: 40595
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001762 RID: 5986
		[Serializable]
		public sealed class PlatformAlias : ValueType
		{
			// Token: 0x06019217 RID: 102935 RVA: 0x005DFB50 File Offset: 0x005DDD50
			// Note: this type is marked as 'beforefieldinit'.
			static PlatformAlias()
			{
				Il2CppClassPointerStore<KeyboardLayout.PlatformAlias>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "PlatformAlias");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardLayout.PlatformAlias>.NativeClassPtr);
				KeyboardLayout.PlatformAlias.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.PlatformAlias>.NativeClassPtr, "Name");
				KeyboardLayout.PlatformAlias.NativeFieldInfoPtr_Alias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.PlatformAlias>.NativeClassPtr, "Alias");
			}

			// Token: 0x06019218 RID: 102936 RVA: 0x000D23C1 File Offset: 0x000D05C1
			public PlatformAlias(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019219 RID: 102937 RVA: 0x000D23CA File Offset: 0x000D05CA
			public PlatformAlias() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardLayout.PlatformAlias>.NativeClassPtr))
			{
			}

			// Token: 0x170080AB RID: 32939
			// (get) Token: 0x0601921A RID: 102938 RVA: 0x005DFBA4 File Offset: 0x005DDDA4
			// (set) Token: 0x0601921B RID: 102939 RVA: 0x000D23DC File Offset: 0x000D05DC
			public unsafe string Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.PlatformAlias.NativeFieldInfoPtr_Name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.PlatformAlias.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080AC RID: 32940
			// (get) Token: 0x0601921C RID: 102940 RVA: 0x005DFBCC File Offset: 0x005DDDCC
			// (set) Token: 0x0601921D RID: 102941 RVA: 0x000D23FB File Offset: 0x000D05FB
			public unsafe string Alias
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.PlatformAlias.NativeFieldInfoPtr_Alias);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.PlatformAlias.NativeFieldInfoPtr_Alias), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040103D9 RID: 66521
			private static readonly IntPtr NativeFieldInfoPtr_Name;

			// Token: 0x040103DA RID: 66522
			private static readonly IntPtr NativeFieldInfoPtr_Alias;
		}

		// Token: 0x02001763 RID: 5987
		[Serializable]
		public sealed class KeyInfo : ValueType
		{
			// Token: 0x0601921E RID: 102942 RVA: 0x005DFBF4 File Offset: 0x005DDDF4
			// Note: this type is marked as 'beforefieldinit'.
			static KeyInfo()
			{
				Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "KeyInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr);
				KeyboardLayout.KeyInfo.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, "Name");
				KeyboardLayout.KeyInfo.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, "DisplayName");
				KeyboardLayout.KeyInfo.NativeFieldInfoPtr_ShortDisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, "ShortDisplayName");
				KeyboardLayout.KeyInfo.NativeMethodInfoPtr_GetNameCharacters_Public_IEnumerable_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, 100693369);
			}

			// Token: 0x0601921F RID: 102943 RVA: 0x005DFC70 File Offset: 0x005DDE70
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 312774, RefRangeEnd = 312775, XrefRangeStart = 312768, XrefRangeEnd = 312774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<char> GetNameCharacters()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo.NativeMethodInfoPtr_GetNameCharacters_Public_IEnumerable_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<char>>(intPtr3) : null;
			}

			// Token: 0x06019220 RID: 102944 RVA: 0x000D241A File Offset: 0x000D061A
			public KeyInfo(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019221 RID: 102945 RVA: 0x000D2423 File Offset: 0x000D0623
			public KeyInfo() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr))
			{
			}

			// Token: 0x170080AD RID: 32941
			// (get) Token: 0x06019222 RID: 102946 RVA: 0x005DFCB4 File Offset: 0x005DDEB4
			// (set) Token: 0x06019223 RID: 102947 RVA: 0x000D2435 File Offset: 0x000D0635
			public unsafe string Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo.NativeFieldInfoPtr_Name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080AE RID: 32942
			// (get) Token: 0x06019224 RID: 102948 RVA: 0x005DFCDC File Offset: 0x005DDEDC
			// (set) Token: 0x06019225 RID: 102949 RVA: 0x000D2454 File Offset: 0x000D0654
			public unsafe string DisplayName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo.NativeFieldInfoPtr_DisplayName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080AF RID: 32943
			// (get) Token: 0x06019226 RID: 102950 RVA: 0x005DFD04 File Offset: 0x005DDF04
			// (set) Token: 0x06019227 RID: 102951 RVA: 0x000D2473 File Offset: 0x000D0673
			public unsafe string ShortDisplayName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo.NativeFieldInfoPtr_ShortDisplayName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo.NativeFieldInfoPtr_ShortDisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040103DB RID: 66523
			private static readonly IntPtr NativeFieldInfoPtr_Name;

			// Token: 0x040103DC RID: 66524
			private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

			// Token: 0x040103DD RID: 66525
			private static readonly IntPtr NativeFieldInfoPtr_ShortDisplayName;

			// Token: 0x040103DE RID: 66526
			private static readonly IntPtr NativeMethodInfoPtr_GetNameCharacters_Public_IEnumerable_1_Char_0;

			// Token: 0x020019C8 RID: 6600
			[ObfuscatedName("MonomiPark.SlimeRancher.Input.KeyboardLayout+KeyInfo+<GetNameCharacters>d__3")]
			public sealed class _GetNameCharacters_d__3 : Il2CppSystem.Object
			{
				// Token: 0x0601A7D9 RID: 108505 RVA: 0x0061F34C File Offset: 0x0061D54C
				// Note: this type is marked as 'beforefieldinit'.
				static _GetNameCharacters_d__3()
				{
					Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, "<GetNameCharacters>d__3");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr);
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, "<>1__state");
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, "<>2__current");
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, "<>l__initialThreadId");
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, "<>4__this");
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___3____4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, "<>3__<>4__this");
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, "<>7__wrap1");
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, "<>7__wrap2");
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, 100693370);
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, 100693371);
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, 100693372);
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Char__get_Current_Private_Virtual_Final_New_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, 100693373);
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, 100693374);
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, 100693375);
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Char__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, 100693376);
					KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr, 100693377);
				}

				// Token: 0x0601A7DA RID: 108506 RVA: 0x0061F4A4 File Offset: 0x0061D6A4
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 98579, RefRangeEnd = 98586, XrefRangeStart = 98579, XrefRangeEnd = 98586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _GetNameCharacters_d__3(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardLayout.KeyInfo._GetNameCharacters_d__3>.NativeClassPtr))
				{
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A7DB RID: 108507 RVA: 0x0061F4EC File Offset: 0x0061D6EC
				[CallerCount(19222)]
				[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A7DC RID: 108508 RVA: 0x0061F520 File Offset: 0x0061D720
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312746, XrefRangeEnd = 312751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x1700869C RID: 34460
				// (get) Token: 0x0601A7DD RID: 108509 RVA: 0x0061F55C File Offset: 0x0061D75C
				public unsafe char Current
				{
					[CallerCount(2)]
					[CachedScanResults(RefRangeStart = 312751, RefRangeEnd = 312753, XrefRangeStart = 312751, XrefRangeEnd = 312751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Char__get_Current_Private_Virtual_Final_New_get_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0601A7DE RID: 108510 RVA: 0x0061F598 File Offset: 0x0061D798
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312753, XrefRangeEnd = 312758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x1700869D RID: 34461
				// (get) Token: 0x0601A7DF RID: 108511 RVA: 0x0061F5CC File Offset: 0x0061D7CC
				public unsafe Il2CppSystem.Object Current
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312758, XrefRangeEnd = 312760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
					}
				}

				// Token: 0x0601A7E0 RID: 108512 RVA: 0x0061F60C File Offset: 0x0061D80C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312760, XrefRangeEnd = 312768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IEnumerator<char> System_Collections_Generic_IEnumerable_System_Char__GetEnumerator()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Char__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<char>>(intPtr3) : null;
				}

				// Token: 0x0601A7E1 RID: 108513 RVA: 0x0061F64C File Offset: 0x0061D84C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
				}

				// Token: 0x0601A7E2 RID: 108514 RVA: 0x000DCF91 File Offset: 0x000DB191
				public _GetNameCharacters_d__3(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x17008695 RID: 34453
				// (get) Token: 0x0601A7E3 RID: 108515 RVA: 0x0061F68C File Offset: 0x0061D88C
				// (set) Token: 0x0601A7E4 RID: 108516 RVA: 0x000DCF9A File Offset: 0x000DB19A
				public unsafe int __1__state
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___1__state);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___1__state)) = value;
					}
				}

				// Token: 0x17008696 RID: 34454
				// (get) Token: 0x0601A7E5 RID: 108517 RVA: 0x0061F6B4 File Offset: 0x0061D8B4
				// (set) Token: 0x0601A7E6 RID: 108518 RVA: 0x000DCFB5 File Offset: 0x000DB1B5
				public unsafe char __2__current
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___2__current);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___2__current)) = value;
					}
				}

				// Token: 0x17008697 RID: 34455
				// (get) Token: 0x0601A7E7 RID: 108519 RVA: 0x0061F6DC File Offset: 0x0061D8DC
				// (set) Token: 0x0601A7E8 RID: 108520 RVA: 0x000DCFD0 File Offset: 0x000DB1D0
				public unsafe int __l__initialThreadId
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___l__initialThreadId);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___l__initialThreadId)) = value;
					}
				}

				// Token: 0x17008698 RID: 34456
				// (get) Token: 0x0601A7E9 RID: 108521 RVA: 0x0061F704 File Offset: 0x0061D904
				// (set) Token: 0x0601A7EA RID: 108522 RVA: 0x000DCFEB File Offset: 0x000DB1EB
				public KeyboardLayout.KeyInfo __4__this
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___4__this);
						return new KeyboardLayout.KeyInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___4__this), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x17008699 RID: 34457
				// (get) Token: 0x0601A7EB RID: 108523 RVA: 0x0061F734 File Offset: 0x0061D934
				// (set) Token: 0x0601A7EC RID: 108524 RVA: 0x000DD019 File Offset: 0x000DB219
				public KeyboardLayout.KeyInfo __3____4__this
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___3____4__this);
						return new KeyboardLayout.KeyInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___3____4__this), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyboardLayout.KeyInfo>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x1700869A RID: 34458
				// (get) Token: 0x0601A7ED RID: 108525 RVA: 0x0061F764 File Offset: 0x0061D964
				// (set) Token: 0x0601A7EE RID: 108526 RVA: 0x000DD047 File Offset: 0x000DB247
				public unsafe string __7__wrap1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___7__wrap1);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___7__wrap1), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x1700869B RID: 34459
				// (get) Token: 0x0601A7EF RID: 108527 RVA: 0x0061F78C File Offset: 0x0061D98C
				// (set) Token: 0x0601A7F0 RID: 108528 RVA: 0x000DD066 File Offset: 0x000DB266
				public unsafe int __7__wrap2
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___7__wrap2);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.KeyInfo._GetNameCharacters_d__3.NativeFieldInfoPtr___7__wrap2)) = value;
					}
				}

				// Token: 0x0401116C RID: 69996
				private static readonly IntPtr NativeFieldInfoPtr___1__state;

				// Token: 0x0401116D RID: 69997
				private static readonly IntPtr NativeFieldInfoPtr___2__current;

				// Token: 0x0401116E RID: 69998
				private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

				// Token: 0x0401116F RID: 69999
				private static readonly IntPtr NativeFieldInfoPtr___4__this;

				// Token: 0x04011170 RID: 70000
				private static readonly IntPtr NativeFieldInfoPtr___3____4__this;

				// Token: 0x04011171 RID: 70001
				private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

				// Token: 0x04011172 RID: 70002
				private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

				// Token: 0x04011173 RID: 70003
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x04011174 RID: 70004
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x04011175 RID: 70005
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x04011176 RID: 70006
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Char__get_Current_Private_Virtual_Final_New_get_Char_0;

				// Token: 0x04011177 RID: 70007
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x04011178 RID: 70008
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

				// Token: 0x04011179 RID: 70009
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Char__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Char_0;

				// Token: 0x0401117A RID: 70010
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
			}
		}

		// Token: 0x02001764 RID: 5988
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.KeyboardLayout+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019228 RID: 102952 RVA: 0x005DFD2C File Offset: 0x005DDF2C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<KeyboardLayout.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardLayout.__c>.NativeClassPtr);
				KeyboardLayout.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.__c>.NativeClassPtr, "<>9");
				KeyboardLayout.__c.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.__c>.NativeClassPtr, "<>9__16_0");
				KeyboardLayout.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.__c>.NativeClassPtr, 100693379);
				KeyboardLayout.__c.NativeMethodInfoPtr__UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_b__16_0_Internal_IEnumerable_1_Char_KeyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.__c>.NativeClassPtr, 100693380);
			}

			// Token: 0x06019229 RID: 102953 RVA: 0x005DFDA8 File Offset: 0x005DDFA8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardLayout.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601922A RID: 102954 RVA: 0x005DFDE4 File Offset: 0x005DDFE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312775, XrefRangeEnd = 312776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<char> _UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_b__16_0(KeyboardLayout.KeyInfo key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.__c.NativeMethodInfoPtr__UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_b__16_0_Internal_IEnumerable_1_Char_KeyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<char>>(intPtr3) : null;
			}

			// Token: 0x0601922B RID: 102955 RVA: 0x000D2492 File Offset: 0x000D0692
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080B0 RID: 32944
			// (get) Token: 0x0601922C RID: 102956 RVA: 0x005DFE3C File Offset: 0x005DE03C
			// (set) Token: 0x0601922D RID: 102957 RVA: 0x000D249B File Offset: 0x000D069B
			public unsafe static KeyboardLayout.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(KeyboardLayout.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardLayout.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(KeyboardLayout.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080B1 RID: 32945
			// (get) Token: 0x0601922E RID: 102958 RVA: 0x005DFE64 File Offset: 0x005DE064
			// (set) Token: 0x0601922F RID: 102959 RVA: 0x000D24AD File Offset: 0x000D06AD
			public unsafe static Func<KeyboardLayout.KeyInfo, IEnumerable<char>> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(KeyboardLayout.__c.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyboardLayout.KeyInfo, IEnumerable<char>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(KeyboardLayout.__c.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040103DF RID: 66527
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040103E0 RID: 66528
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x040103E1 RID: 66529
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040103E2 RID: 66530
			private static readonly IntPtr NativeMethodInfoPtr__UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_b__16_0_Internal_IEnumerable_1_Char_KeyInfo_0;
		}

		// Token: 0x02001765 RID: 5989
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.KeyboardLayout+<>c__DisplayClass15_0")]
		public sealed class __c__DisplayClass15_0 : Il2CppSystem.Object
		{
			// Token: 0x06019230 RID: 102960 RVA: 0x005DFE8C File Offset: 0x005DE08C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass15_0()
			{
				Il2CppClassPointerStore<KeyboardLayout.__c__DisplayClass15_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KeyboardLayout>.NativeClassPtr, "<>c__DisplayClass15_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardLayout.__c__DisplayClass15_0>.NativeClassPtr);
				KeyboardLayout.__c__DisplayClass15_0.NativeFieldInfoPtr_layoutName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayout.__c__DisplayClass15_0>.NativeClassPtr, "layoutName");
				KeyboardLayout.__c__DisplayClass15_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.__c__DisplayClass15_0>.NativeClassPtr, 100693381);
				KeyboardLayout.__c__DisplayClass15_0.NativeMethodInfoPtr__IsLayoutAlias_b__0_Internal_Boolean_PlatformAlias_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayout.__c__DisplayClass15_0>.NativeClassPtr, 100693382);
			}

			// Token: 0x06019231 RID: 102961 RVA: 0x005DFEF4 File Offset: 0x005DE0F4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass15_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardLayout.__c__DisplayClass15_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.__c__DisplayClass15_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019232 RID: 102962 RVA: 0x005DFF30 File Offset: 0x005DE130
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312776, XrefRangeEnd = 312778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsLayoutAlias_b__0(KeyboardLayout.PlatformAlias alias)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(alias));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayout.__c__DisplayClass15_0.NativeMethodInfoPtr__IsLayoutAlias_b__0_Internal_Boolean_PlatformAlias_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019233 RID: 102963 RVA: 0x000D24BF File Offset: 0x000D06BF
			public __c__DisplayClass15_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080B2 RID: 32946
			// (get) Token: 0x06019234 RID: 102964 RVA: 0x005DFF84 File Offset: 0x005DE184
			// (set) Token: 0x06019235 RID: 102965 RVA: 0x000D24C8 File Offset: 0x000D06C8
			public unsafe string layoutName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.__c__DisplayClass15_0.NativeFieldInfoPtr_layoutName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayout.__c__DisplayClass15_0.NativeFieldInfoPtr_layoutName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040103E3 RID: 66531
			private static readonly IntPtr NativeFieldInfoPtr_layoutName;

			// Token: 0x040103E4 RID: 66532
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040103E5 RID: 66533
			private static readonly IntPtr NativeMethodInfoPtr__IsLayoutAlias_b__0_Internal_Boolean_PlatformAlias_0;
		}
	}
}
