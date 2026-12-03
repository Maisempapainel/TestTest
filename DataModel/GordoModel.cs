using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D1A RID: 3354
	public class GordoModel : Il2CppSystem.Object
	{
		// Token: 0x0601157F RID: 71039 RVA: 0x00461E8C File Offset: 0x0046008C
		// Note: this type is marked as 'beforefieldinit'.
		static GordoModel()
		{
			Il2CppClassPointerStore<GordoModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "GordoModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GordoModel>.NativeClassPtr);
			GordoModel.NativeFieldInfoPtr_gordoEatCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "gordoEatCount");
			GordoModel.NativeFieldInfoPtr_fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "fashions");
			GordoModel.NativeFieldInfoPtr_gordoSeen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "gordoSeen");
			GordoModel.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "gameObj");
			GordoModel.NativeFieldInfoPtr_targetCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "targetCount");
			GordoModel.NativeFieldInfoPtr_identifiableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "identifiableType");
			GordoModel.NativeFieldInfoPtr_onDestroyed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "onDestroyed");
			GordoModel.NativeMethodInfoPtr_get_GordoEatenCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697363);
			GordoModel.NativeMethodInfoPtr_set_GordoEatenCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697364);
			GordoModel.NativeMethodInfoPtr_get_GordoSeen_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697365);
			GordoModel.NativeMethodInfoPtr_add_onDestroyed_Private_add_Void_OnDestroyed_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697366);
			GordoModel.NativeMethodInfoPtr_remove_onDestroyed_Private_rem_Void_OnDestroyed_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697367);
			GordoModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697368);
			GordoModel.NativeMethodInfoPtr_SetIdentifiableType_Public_Void_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697369);
			GordoModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697370);
			GordoModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697371);
			GordoModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697372);
			GordoModel.NativeMethodInfoPtr_HasPopped_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697373);
			GordoModel.NativeMethodInfoPtr_DropsKey_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697374);
			GordoModel.NativeMethodInfoPtr_SetSeen_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697375);
			GordoModel.NativeMethodInfoPtr_Push_Public_Void_Int32_List_1_Int32_Boolean_Int32_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697376);
			GordoModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_List_1_Int32_byref_Boolean_byref_Int32_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697377);
			GordoModel.NativeMethodInfoPtr_Destroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697378);
			GordoModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, 100697379);
		}

		// Token: 0x170059C0 RID: 22976
		// (get) Token: 0x06011580 RID: 71040 RVA: 0x0046209C File Offset: 0x0046029C
		// (set) Token: 0x06011581 RID: 71041 RVA: 0x004620D8 File Offset: 0x004602D8
		public unsafe int GordoEatenCount
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1045, RefRangeEnd = 1058, XrefRangeStart = 1045, XrefRangeEnd = 1058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_get_GordoEatenCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 347853, RefRangeEnd = 347854, XrefRangeStart = 347853, XrefRangeEnd = 347853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_set_GordoEatenCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170059C1 RID: 22977
		// (get) Token: 0x06011582 RID: 71042 RVA: 0x00462118 File Offset: 0x00460318
		public unsafe bool GordoSeen
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_get_GordoSeen_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06011583 RID: 71043 RVA: 0x00462154 File Offset: 0x00460354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347854, XrefRangeEnd = 347858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onDestroyed(GordoModel.OnDestroyed value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_add_onDestroyed_Private_add_Void_OnDestroyed_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011584 RID: 71044 RVA: 0x00462198 File Offset: 0x00460398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347858, XrefRangeEnd = 347862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onDestroyed(GordoModel.OnDestroyed value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_remove_onDestroyed_Private_rem_Void_OnDestroyed_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011585 RID: 71045 RVA: 0x004621DC File Offset: 0x004603DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347862, XrefRangeEnd = 347871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011586 RID: 71046 RVA: 0x00462220 File Offset: 0x00460420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIdentifiableType(IdentifiableType ident)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ident);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_SetIdentifiableType_Public_Void_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011587 RID: 71047 RVA: 0x00462264 File Offset: 0x00460464
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 31957, RefRangeEnd = 31958, XrefRangeStart = 31957, XrefRangeEnd = 31958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011588 RID: 71048 RVA: 0x00462298 File Offset: 0x00460498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347871, XrefRangeEnd = 347882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011589 RID: 71049 RVA: 0x004622CC File Offset: 0x004604CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347882, XrefRangeEnd = 347893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601158A RID: 71050 RVA: 0x00462300 File Offset: 0x00460500
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 347893, RefRangeEnd = 347896, XrefRangeStart = 347893, XrefRangeEnd = 347893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasPopped()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_HasPopped_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601158B RID: 71051 RVA: 0x0046233C File Offset: 0x0046053C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347896, XrefRangeEnd = 347904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DropsKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_DropsKey_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601158C RID: 71052 RVA: 0x00462378 File Offset: 0x00460578
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 65406, RefRangeEnd = 65408, XrefRangeStart = 65406, XrefRangeEnd = 65408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSeen(bool isSeen = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isSeen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_SetSeen_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601158D RID: 71053 RVA: 0x004623B8 File Offset: 0x004605B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347923, RefRangeEnd = 347924, XrefRangeStart = 347904, XrefRangeEnd = 347923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(int gordoEatenCount, List<int> fashions, bool seen, int typeId, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref gordoEatenCount;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fashions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seen;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_Push_Public_Void_Int32_List_1_Int32_Boolean_Int32_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601158E RID: 71054 RVA: 0x00462438 File Offset: 0x00460638
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347940, RefRangeEnd = 347941, XrefRangeStart = 347924, XrefRangeEnd = 347940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out int gordoEatenCount, out List<int> fashions, out bool seen, out int typeId, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &gordoEatenCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &seen;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &typeId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_List_1_Int32_byref_Boolean_byref_Int32_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			fashions = ((intPtr4 == 0) ? null : new List<int>(intPtr4));
		}

		// Token: 0x0601158F RID: 71055 RVA: 0x004624C8 File Offset: 0x004606C8
		[CallerCount(0)]
		public unsafe void Destroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr_Destroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011590 RID: 71056 RVA: 0x004624FC File Offset: 0x004606FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347941, XrefRangeEnd = 347949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GordoModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GordoModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011591 RID: 71057 RVA: 0x00094C14 File Offset: 0x00092E14
		public GordoModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059B9 RID: 22969
		// (get) Token: 0x06011592 RID: 71058 RVA: 0x00462538 File Offset: 0x00460738
		// (set) Token: 0x06011593 RID: 71059 RVA: 0x00094C1D File Offset: 0x00092E1D
		public unsafe int gordoEatCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_gordoEatCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_gordoEatCount)) = value;
			}
		}

		// Token: 0x170059BA RID: 22970
		// (get) Token: 0x06011594 RID: 71060 RVA: 0x00462560 File Offset: 0x00460760
		// (set) Token: 0x06011595 RID: 71061 RVA: 0x00094C38 File Offset: 0x00092E38
		public unsafe List<IdentifiableType> fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059BB RID: 22971
		// (get) Token: 0x06011596 RID: 71062 RVA: 0x00462590 File Offset: 0x00460790
		// (set) Token: 0x06011597 RID: 71063 RVA: 0x00094C57 File Offset: 0x00092E57
		public unsafe bool gordoSeen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_gordoSeen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_gordoSeen)) = value;
			}
		}

		// Token: 0x170059BC RID: 22972
		// (get) Token: 0x06011598 RID: 71064 RVA: 0x004625B8 File Offset: 0x004607B8
		// (set) Token: 0x06011599 RID: 71065 RVA: 0x00094C72 File Offset: 0x00092E72
		public unsafe GameObject gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059BD RID: 22973
		// (get) Token: 0x0601159A RID: 71066 RVA: 0x004625E8 File Offset: 0x004607E8
		// (set) Token: 0x0601159B RID: 71067 RVA: 0x00094C91 File Offset: 0x00092E91
		public unsafe int targetCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_targetCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_targetCount)) = value;
			}
		}

		// Token: 0x170059BE RID: 22974
		// (get) Token: 0x0601159C RID: 71068 RVA: 0x00462610 File Offset: 0x00460810
		// (set) Token: 0x0601159D RID: 71069 RVA: 0x00094CAC File Offset: 0x00092EAC
		public unsafe IdentifiableType identifiableType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_identifiableType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_identifiableType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059BF RID: 22975
		// (get) Token: 0x0601159E RID: 71070 RVA: 0x00462640 File Offset: 0x00460840
		// (set) Token: 0x0601159F RID: 71071 RVA: 0x00094CCB File Offset: 0x00092ECB
		public unsafe GordoModel.OnDestroyed onDestroyed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_onDestroyed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GordoModel.OnDestroyed>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoModel.NativeFieldInfoPtr_onDestroyed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B432 RID: 46130
		private static readonly IntPtr NativeFieldInfoPtr_gordoEatCount;

		// Token: 0x0400B433 RID: 46131
		private static readonly IntPtr NativeFieldInfoPtr_fashions;

		// Token: 0x0400B434 RID: 46132
		private static readonly IntPtr NativeFieldInfoPtr_gordoSeen;

		// Token: 0x0400B435 RID: 46133
		private static readonly IntPtr NativeFieldInfoPtr_gameObj;

		// Token: 0x0400B436 RID: 46134
		private static readonly IntPtr NativeFieldInfoPtr_targetCount;

		// Token: 0x0400B437 RID: 46135
		private static readonly IntPtr NativeFieldInfoPtr_identifiableType;

		// Token: 0x0400B438 RID: 46136
		private static readonly IntPtr NativeFieldInfoPtr_onDestroyed;

		// Token: 0x0400B439 RID: 46137
		private static readonly IntPtr NativeMethodInfoPtr_get_GordoEatenCount_Public_get_Int32_0;

		// Token: 0x0400B43A RID: 46138
		private static readonly IntPtr NativeMethodInfoPtr_set_GordoEatenCount_Public_set_Void_Int32_0;

		// Token: 0x0400B43B RID: 46139
		private static readonly IntPtr NativeMethodInfoPtr_get_GordoSeen_Public_get_Boolean_0;

		// Token: 0x0400B43C RID: 46140
		private static readonly IntPtr NativeMethodInfoPtr_add_onDestroyed_Private_add_Void_OnDestroyed_0;

		// Token: 0x0400B43D RID: 46141
		private static readonly IntPtr NativeMethodInfoPtr_remove_onDestroyed_Private_rem_Void_OnDestroyed_0;

		// Token: 0x0400B43E RID: 46142
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B43F RID: 46143
		private static readonly IntPtr NativeMethodInfoPtr_SetIdentifiableType_Public_Void_IdentifiableType_0;

		// Token: 0x0400B440 RID: 46144
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B441 RID: 46145
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B442 RID: 46146
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B443 RID: 46147
		private static readonly IntPtr NativeMethodInfoPtr_HasPopped_Public_Boolean_0;

		// Token: 0x0400B444 RID: 46148
		private static readonly IntPtr NativeMethodInfoPtr_DropsKey_Public_Boolean_0;

		// Token: 0x0400B445 RID: 46149
		private static readonly IntPtr NativeMethodInfoPtr_SetSeen_Public_Void_Boolean_0;

		// Token: 0x0400B446 RID: 46150
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Int32_List_1_Int32_Boolean_Int32_ILoadReferenceTranslation_0;

		// Token: 0x0400B447 RID: 46151
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_List_1_Int32_byref_Boolean_byref_Int32_ISaveReferenceTranslation_0;

		// Token: 0x0400B448 RID: 46152
		private static readonly IntPtr NativeMethodInfoPtr_Destroy_Public_Void_0;

		// Token: 0x0400B449 RID: 46153
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200187F RID: 6271
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019BAC RID: 105388 RVA: 0x005FBE5C File Offset: 0x005FA05C
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<GordoModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "Participant");
				GordoModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GordoModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel.Participant>.NativeClassPtr, 100697380);
				GordoModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GordoModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel.Participant>.NativeClassPtr, 100697381);
				GordoModel.Participant.NativeMethodInfoPtr_OnResetEatenCount_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel.Participant>.NativeClassPtr, 100697382);
			}

			// Token: 0x06019BAD RID: 105389 RVA: 0x005FBEBC File Offset: 0x005FA0BC
			[CallerCount(0)]
			public unsafe virtual void InitModel(GordoModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GordoModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GordoModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BAE RID: 105390 RVA: 0x005FBF0C File Offset: 0x005FA10C
			[CallerCount(0)]
			public unsafe virtual void SetModel(GordoModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GordoModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GordoModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BAF RID: 105391 RVA: 0x005FBF5C File Offset: 0x005FA15C
			[CallerCount(0)]
			public unsafe virtual void OnResetEatenCount()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GordoModel.Participant.NativeMethodInfoPtr_OnResetEatenCount_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BB0 RID: 105392 RVA: 0x000D6E8B File Offset: 0x000D508B
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040109C7 RID: 68039
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GordoModel_0;

			// Token: 0x040109C8 RID: 68040
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GordoModel_0;

			// Token: 0x040109C9 RID: 68041
			private static readonly IntPtr NativeMethodInfoPtr_OnResetEatenCount_Public_Abstract_Virtual_New_Void_0;
		}

		// Token: 0x02001880 RID: 6272
		public sealed class OnDestroyed : MulticastDelegate
		{
			// Token: 0x06019BB1 RID: 105393 RVA: 0x005FBF98 File Offset: 0x005FA198
			// Note: this type is marked as 'beforefieldinit'.
			static OnDestroyed()
			{
				Il2CppClassPointerStore<GordoModel.OnDestroyed>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GordoModel>.NativeClassPtr, "OnDestroyed");
				GordoModel.OnDestroyed.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel.OnDestroyed>.NativeClassPtr, 100697383);
				GordoModel.OnDestroyed.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel.OnDestroyed>.NativeClassPtr, 100697384);
				GordoModel.OnDestroyed.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel.OnDestroyed>.NativeClassPtr, 100697385);
				GordoModel.OnDestroyed.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoModel.OnDestroyed>.NativeClassPtr, 100697386);
			}

			// Token: 0x06019BB2 RID: 105394 RVA: 0x005FC00C File Offset: 0x005FA20C
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDestroyed(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GordoModel.OnDestroyed>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.OnDestroyed.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BB3 RID: 105395 RVA: 0x005FC068 File Offset: 0x005FA268
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.OnDestroyed.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BB4 RID: 105396 RVA: 0x005FC09C File Offset: 0x005FA29C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.OnDestroyed.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019BB5 RID: 105397 RVA: 0x005FC100 File Offset: 0x005FA300
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoModel.OnDestroyed.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BB6 RID: 105398 RVA: 0x000D6E94 File Offset: 0x000D5094
			public OnDestroyed(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019BB7 RID: 105399 RVA: 0x000D6E9D File Offset: 0x000D509D
			public static implicit operator GordoModel.OnDestroyed(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<GordoModel.OnDestroyed>(A_0);
			}

			// Token: 0x06019BB8 RID: 105400 RVA: 0x000D6EA5 File Offset: 0x000D50A5
			public static GordoModel.OnDestroyed operator +(GordoModel.OnDestroyed A_0, GordoModel.OnDestroyed A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<GordoModel.OnDestroyed>();
			}

			// Token: 0x06019BB9 RID: 105401 RVA: 0x000D6EB3 File Offset: 0x000D50B3
			public static GordoModel.OnDestroyed operator -(GordoModel.OnDestroyed A_0, GordoModel.OnDestroyed A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<GordoModel.OnDestroyed>();
				}
				return result;
			}

			// Token: 0x040109CA RID: 68042
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040109CB RID: 68043
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x040109CC RID: 68044
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x040109CD RID: 68045
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
