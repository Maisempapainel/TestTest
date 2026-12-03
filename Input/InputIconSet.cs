using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA7 RID: 2983
	public class InputIconSet<T> : ScriptableObject
	{
		// Token: 0x0600F3E7 RID: 62439 RVA: 0x003F1A84 File Offset: 0x003EFC84
		// Note: this type is marked as 'beforefieldinit'.
		static InputIconSet()
		{
			Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputIconSet`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr);
			InputIconSet<T>.NativeFieldInfoPtr__items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr, "_items");
			InputIconSet<T>.NativeMethodInfoPtr_IconForBinding_Public_Virtual_Final_New_IInputIcon_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr, 100693318);
			InputIconSet<T>.NativeMethodInfoPtr_IconsForBindings_Public_Virtual_Final_New_IEnumerable_1_IInputIcon_ReadOnlyArray_1_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr, 100693319);
			InputIconSet<T>.NativeMethodInfoPtr_IconsForBindings_Public_Virtual_Final_New_Void_ReadOnlyArray_1_InputBinding_List_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr, 100693320);
			InputIconSet<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr, 100693321);
		}

		// Token: 0x0600F3E8 RID: 62440 RVA: 0x003F1B54 File Offset: 0x003EFD54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312211, XrefRangeEnd = 312219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IInputIcon IconForBinding(InputBinding binding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>.NativeMethodInfoPtr_IconForBinding_Public_Virtual_Final_New_IInputIcon_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIcon>(intPtr3) : null;
		}

		// Token: 0x0600F3E9 RID: 62441 RVA: 0x003F1BAC File Offset: 0x003EFDAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312219, XrefRangeEnd = 312224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<IInputIcon> IconsForBindings(ReadOnlyArray<InputBinding> bindings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bindings));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>.NativeMethodInfoPtr_IconsForBindings_Public_Virtual_Final_New_IEnumerable_1_IInputIcon_ReadOnlyArray_1_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IInputIcon>>(intPtr3) : null;
		}

		// Token: 0x0600F3EA RID: 62442 RVA: 0x003F1C04 File Offset: 0x003EFE04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312224, XrefRangeEnd = 312236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void IconsForBindings(ReadOnlyArray<InputBinding> bindings, List<IInputIcon> outResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bindings));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>.NativeMethodInfoPtr_IconsForBindings_Public_Virtual_Final_New_Void_ReadOnlyArray_1_InputBinding_List_1_IInputIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3EB RID: 62443 RVA: 0x003F1C60 File Offset: 0x003EFE60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 312246, RefRangeEnd = 312248, XrefRangeStart = 312236, XrefRangeEnd = 312246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputIconSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3EC RID: 62444 RVA: 0x00083042 File Offset: 0x00081242
		public InputIconSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E8B RID: 20107
		// (get) Token: 0x0600F3ED RID: 62445 RVA: 0x003F1C9C File Offset: 0x003EFE9C
		// (set) Token: 0x0600F3EE RID: 62446 RVA: 0x0008304B File Offset: 0x0008124B
		public unsafe List<T> _items
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>.NativeFieldInfoPtr__items);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>.NativeFieldInfoPtr__items), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009E5A RID: 40538
		private static readonly IntPtr NativeFieldInfoPtr__items;

		// Token: 0x04009E5B RID: 40539
		private static readonly IntPtr NativeMethodInfoPtr_IconForBinding_Public_Virtual_Final_New_IInputIcon_InputBinding_0;

		// Token: 0x04009E5C RID: 40540
		private static readonly IntPtr NativeMethodInfoPtr_IconsForBindings_Public_Virtual_Final_New_IEnumerable_1_IInputIcon_ReadOnlyArray_1_InputBinding_0;

		// Token: 0x04009E5D RID: 40541
		private static readonly IntPtr NativeMethodInfoPtr_IconsForBindings_Public_Virtual_Final_New_Void_ReadOnlyArray_1_InputBinding_List_1_IInputIcon_0;

		// Token: 0x04009E5E RID: 40542
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02001760 RID: 5984
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputIconSet`1+<IconsForBindings>d__2")]
		public sealed class _IconsForBindings_d__2 : Il2CppSystem.Object
		{
			// Token: 0x060191D5 RID: 102869 RVA: 0x005DEF58 File Offset: 0x005DD158
			// Note: this type is marked as 'beforefieldinit'.
			static _IconsForBindings_d__2()
			{
				Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputIconSet<T>>.NativeClassPtr, "<IconsForBindings>d__2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr);
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "<>1__state");
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "<>2__current");
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "<>l__initialThreadId");
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr_bindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "bindings");
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___3__bindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "<>3__bindings");
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "<>4__this");
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__itemIndex_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "<itemIndex>5__2");
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__entry_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "<entry>5__3");
				InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__bindingIndex_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, "<bindingIndex>5__4");
				InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, 100693322);
				InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, 100693323);
				InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, 100693324);
				InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Input_IInputIcon__get_Current_Private_Virtual_Final_New_get_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, 100693325);
				InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, 100693326);
				InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, 100693327);
				InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Input_IInputIcon__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, 100693328);
				InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr, 100693329);
			}

			// Token: 0x060191D6 RID: 102870 RVA: 0x005DF114 File Offset: 0x005DD314
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _IconsForBindings_d__2(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputIconSet<T>._IconsForBindings_d__2>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191D7 RID: 102871 RVA: 0x005DF15C File Offset: 0x005DD35C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191D8 RID: 102872 RVA: 0x005DF190 File Offset: 0x005DD390
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312181, XrefRangeEnd = 312195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17008099 RID: 32921
			// (get) Token: 0x060191D9 RID: 102873 RVA: 0x005DF1CC File Offset: 0x005DD3CC
			public unsafe IInputIcon Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Input_IInputIcon__get_Current_Private_Virtual_Final_New_get_IInputIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIcon>(intPtr3) : null;
				}
			}

			// Token: 0x060191DA RID: 102874 RVA: 0x005DF20C File Offset: 0x005DD40C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700809A RID: 32922
			// (get) Token: 0x060191DB RID: 102875 RVA: 0x005DF240 File Offset: 0x005DD440
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060191DC RID: 102876 RVA: 0x005DF280 File Offset: 0x005DD480
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312195, XrefRangeEnd = 312203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<IInputIcon> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Input_IInputIcon__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Input_IInputIcon__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IInputIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<IInputIcon>>(intPtr3) : null;
			}

			// Token: 0x060191DD RID: 102877 RVA: 0x005DF2C0 File Offset: 0x005DD4C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312203, XrefRangeEnd = 312211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputIconSet<T>._IconsForBindings_d__2.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060191DE RID: 102878 RVA: 0x000D20D6 File Offset: 0x000D02D6
			public _IconsForBindings_d__2(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008090 RID: 32912
			// (get) Token: 0x060191DF RID: 102879 RVA: 0x005DF300 File Offset: 0x005DD500
			// (set) Token: 0x060191E0 RID: 102880 RVA: 0x000D20DF File Offset: 0x000D02DF
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17008091 RID: 32913
			// (get) Token: 0x060191E1 RID: 102881 RVA: 0x005DF328 File Offset: 0x005DD528
			// (set) Token: 0x060191E2 RID: 102882 RVA: 0x000D20FA File Offset: 0x000D02FA
			public unsafe IInputIcon __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInputIcon>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008092 RID: 32914
			// (get) Token: 0x060191E3 RID: 102883 RVA: 0x005DF358 File Offset: 0x005DD558
			// (set) Token: 0x060191E4 RID: 102884 RVA: 0x000D2119 File Offset: 0x000D0319
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17008093 RID: 32915
			// (get) Token: 0x060191E5 RID: 102885 RVA: 0x005DF380 File Offset: 0x005DD580
			// (set) Token: 0x060191E6 RID: 102886 RVA: 0x000D2134 File Offset: 0x000D0334
			public ReadOnlyArray<InputBinding> bindings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr_bindings);
					return new ReadOnlyArray<InputBinding>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlyArray<InputBinding>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr_bindings), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlyArray<InputBinding>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17008094 RID: 32916
			// (get) Token: 0x060191E7 RID: 102887 RVA: 0x005DF3B0 File Offset: 0x005DD5B0
			// (set) Token: 0x060191E8 RID: 102888 RVA: 0x000D2162 File Offset: 0x000D0362
			public ReadOnlyArray<InputBinding> __3__bindings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___3__bindings);
					return new ReadOnlyArray<InputBinding>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlyArray<InputBinding>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___3__bindings), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlyArray<InputBinding>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17008095 RID: 32917
			// (get) Token: 0x060191E9 RID: 102889 RVA: 0x005DF3E0 File Offset: 0x005DD5E0
			// (set) Token: 0x060191EA RID: 102890 RVA: 0x000D2190 File Offset: 0x000D0390
			public unsafe InputIconSet<T> __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputIconSet<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008096 RID: 32918
			// (get) Token: 0x060191EB RID: 102891 RVA: 0x005DF410 File Offset: 0x005DD610
			// (set) Token: 0x060191EC RID: 102892 RVA: 0x000D21AF File Offset: 0x000D03AF
			public unsafe int _itemIndex_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__itemIndex_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__itemIndex_5__2)) = value;
				}
			}

			// Token: 0x17008097 RID: 32919
			// (get) Token: 0x060191ED RID: 102893 RVA: 0x005DF438 File Offset: 0x005DD638
			// (set) Token: 0x060191EE RID: 102894 RVA: 0x005DF460 File Offset: 0x005DD660
			public unsafe T _entry_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__entry_5__3);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__entry_5__3);
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x17008098 RID: 32920
			// (get) Token: 0x060191EF RID: 102895 RVA: 0x005DF508 File Offset: 0x005DD708
			// (set) Token: 0x060191F0 RID: 102896 RVA: 0x000D21CA File Offset: 0x000D03CA
			public unsafe int _bindingIndex_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__bindingIndex_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputIconSet<T>._IconsForBindings_d__2.NativeFieldInfoPtr__bindingIndex_5__4)) = value;
				}
			}

			// Token: 0x040103B2 RID: 66482
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x040103B3 RID: 66483
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x040103B4 RID: 66484
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x040103B5 RID: 66485
			private static readonly IntPtr NativeFieldInfoPtr_bindings;

			// Token: 0x040103B6 RID: 66486
			private static readonly IntPtr NativeFieldInfoPtr___3__bindings;

			// Token: 0x040103B7 RID: 66487
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x040103B8 RID: 66488
			private static readonly IntPtr NativeFieldInfoPtr__itemIndex_5__2;

			// Token: 0x040103B9 RID: 66489
			private static readonly IntPtr NativeFieldInfoPtr__entry_5__3;

			// Token: 0x040103BA RID: 66490
			private static readonly IntPtr NativeFieldInfoPtr__bindingIndex_5__4;

			// Token: 0x040103BB RID: 66491
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040103BC RID: 66492
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040103BD RID: 66493
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040103BE RID: 66494
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Input_IInputIcon__get_Current_Private_Virtual_Final_New_get_IInputIcon_0;

			// Token: 0x040103BF RID: 66495
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040103C0 RID: 66496
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040103C1 RID: 66497
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Input_IInputIcon__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IInputIcon_0;

			// Token: 0x040103C2 RID: 66498
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
