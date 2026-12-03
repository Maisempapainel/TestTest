using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A4C RID: 2636
	public class PaletteDirector : MonoBehaviour
	{
		// Token: 0x0600D692 RID: 54930 RVA: 0x00393D08 File Offset: 0x00391F08
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteDirector()
		{
			Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PaletteDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr);
			PaletteDirector.NativeFieldInfoPtr__palettes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, "_palettes");
			PaletteDirector.NativeFieldInfoPtr__paletteTargets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, "_paletteTargets");
			PaletteDirector.NativeFieldInfoPtr__paletteInventoryModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, "_paletteInventoryModel");
			PaletteDirector.NativeFieldInfoPtr__pediaDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, "_pediaDirector");
			PaletteDirector.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, "_model");
			PaletteDirector.NativeFieldInfoPtr__applicators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, "_applicators");
			PaletteDirector.NativeFieldInfoPtr__palettesByPediaId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, "_palettesByPediaId");
			PaletteDirector.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689136);
			PaletteDirector.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689137);
			PaletteDirector.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689138);
			PaletteDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_DataModel_RanchModel_IParticipant_InitModel_Private_Virtual_Final_New_Void_RanchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689139);
			PaletteDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_DataModel_RanchModel_IParticipant_SetModel_Private_Virtual_Final_New_Void_RanchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689140);
			PaletteDirector.NativeMethodInfoPtr_InitForLevel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689141);
			PaletteDirector.NativeMethodInfoPtr_IsOwned_Public_Boolean_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689142);
			PaletteDirector.NativeMethodInfoPtr_IsOwned_Public_Boolean_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689143);
			PaletteDirector.NativeMethodInfoPtr_IsOwnedByReferenceId_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689144);
			PaletteDirector.NativeMethodInfoPtr_SetOwned_Public_Boolean_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689145);
			PaletteDirector.NativeMethodInfoPtr_GetPalettesOwnedByPlayer_Public_Void_PaletteTarget_List_1_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689146);
			PaletteDirector.NativeMethodInfoPtr_DoesPlayerOwnAnyNonDefaultPalettes_Public_Boolean_PaletteTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689147);
			PaletteDirector.NativeMethodInfoPtr_SetPalette_Public_Void_PaletteTarget_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689148);
			PaletteDirector.NativeMethodInfoPtr_Register_Public_Void_ApplyPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689149);
			PaletteDirector.NativeMethodInfoPtr_Unregister_Public_Void_ApplyPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689150);
			PaletteDirector.NativeMethodInfoPtr_GetPaletteForTarget_Public_Palette_PaletteTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689151);
			PaletteDirector.NativeMethodInfoPtr_GetPaletteByPediaEntry_Public_Palette_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689152);
			PaletteDirector.NativeMethodInfoPtr_GetPaletteByPediaEntry_Public_TPaletteType_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689153);
			PaletteDirector.NativeMethodInfoPtr_GetAllAppliedPalettes_Public_IEnumerable_1_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689154);
			PaletteDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, 100689155);
		}

		// Token: 0x0600D693 RID: 54931 RVA: 0x00393F54 File Offset: 0x00392154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258561, XrefRangeEnd = 258619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D694 RID: 54932 RVA: 0x00393F88 File Offset: 0x00392188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258619, XrefRangeEnd = 258622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D695 RID: 54933 RVA: 0x00393FBC File Offset: 0x003921BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258622, XrefRangeEnd = 258646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D696 RID: 54934 RVA: 0x00393FF0 File Offset: 0x003921F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258646, XrefRangeEnd = 258649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_DataModel_RanchModel_IParticipant_InitModel(RanchModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_DataModel_RanchModel_IParticipant_InitModel_Private_Virtual_Final_New_Void_RanchModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D697 RID: 54935 RVA: 0x00394034 File Offset: 0x00392234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258649, XrefRangeEnd = 258652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_DataModel_RanchModel_IParticipant_SetModel(RanchModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_DataModel_RanchModel_IParticipant_SetModel_Private_Virtual_Final_New_Void_RanchModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D698 RID: 54936 RVA: 0x00394078 File Offset: 0x00392278
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258657, RefRangeEnd = 258658, XrefRangeStart = 258652, XrefRangeEnd = 258657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitForLevel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_InitForLevel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D699 RID: 54937 RVA: 0x003940AC File Offset: 0x003922AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258667, RefRangeEnd = 258668, XrefRangeStart = 258658, XrefRangeEnd = 258667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOwned(Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_IsOwned_Public_Boolean_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600D69A RID: 54938 RVA: 0x003940FC File Offset: 0x003922FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258681, RefRangeEnd = 258682, XrefRangeStart = 258668, XrefRangeEnd = 258681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOwned(PediaEntry pediaEntry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(pediaEntry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_IsOwned_Public_Boolean_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600D69B RID: 54939 RVA: 0x0039414C File Offset: 0x0039234C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258682, XrefRangeEnd = 258684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOwnedByReferenceId(string referenceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(referenceId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_IsOwnedByReferenceId_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600D69C RID: 54940 RVA: 0x0039419C File Offset: 0x0039239C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258684, XrefRangeEnd = 258686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetOwned(Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_SetOwned_Public_Boolean_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600D69D RID: 54941 RVA: 0x003941EC File Offset: 0x003923EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258697, RefRangeEnd = 258698, XrefRangeStart = 258686, XrefRangeEnd = 258697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetPalettesOwnedByPlayer(PaletteTarget target, List<Palette> ownedPalettes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ownedPalettes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_GetPalettesOwnedByPlayer_Public_Void_PaletteTarget_List_1_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D69E RID: 54942 RVA: 0x00394240 File Offset: 0x00392440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258698, XrefRangeEnd = 258714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesPlayerOwnAnyNonDefaultPalettes(PaletteTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_DoesPlayerOwnAnyNonDefaultPalettes_Public_Boolean_PaletteTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600D69F RID: 54943 RVA: 0x00394290 File Offset: 0x00392490
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 258739, RefRangeEnd = 258741, XrefRangeStart = 258714, XrefRangeEnd = 258739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPalette(PaletteTarget target, Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_SetPalette_Public_Void_PaletteTarget_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6A0 RID: 54944 RVA: 0x003942E4 File Offset: 0x003924E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258741, XrefRangeEnd = 258751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Register(ApplyPalette applyPalette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(applyPalette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_Register_Public_Void_ApplyPalette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6A1 RID: 54945 RVA: 0x00394328 File Offset: 0x00392528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258751, XrefRangeEnd = 258761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unregister(ApplyPalette applyPalette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(applyPalette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_Unregister_Public_Void_ApplyPalette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6A2 RID: 54946 RVA: 0x0039436C File Offset: 0x0039256C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 258763, RefRangeEnd = 258767, XrefRangeStart = 258761, XrefRangeEnd = 258763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Palette GetPaletteForTarget(PaletteTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_GetPaletteForTarget_Public_Palette_PaletteTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Palette>(intPtr3) : null;
		}

		// Token: 0x0600D6A3 RID: 54947 RVA: 0x003943BC File Offset: 0x003925BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 258777, RefRangeEnd = 258779, XrefRangeStart = 258767, XrefRangeEnd = 258777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Palette GetPaletteByPediaEntry(PediaEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_GetPaletteByPediaEntry_Public_Palette_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Palette>(intPtr3) : null;
		}

		// Token: 0x0600D6A4 RID: 54948 RVA: 0x0039440C File Offset: 0x0039260C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258779, XrefRangeEnd = 258787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TPaletteType GetPaletteByPediaEntry<TPaletteType>(PediaEntry entry) where TPaletteType : Palette
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.MethodInfoStoreGeneric_GetPaletteByPediaEntry_Public_TPaletteType_PediaEntry_0<TPaletteType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TPaletteType>(intPtr, false, true);
		}

		// Token: 0x0600D6A5 RID: 54949 RVA: 0x00394458 File Offset: 0x00392658
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258789, RefRangeEnd = 258790, XrefRangeStart = 258787, XrefRangeEnd = 258789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<Palette> GetAllAppliedPalettes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr_GetAllAppliedPalettes_Public_IEnumerable_1_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Palette>>(intPtr3) : null;
		}

		// Token: 0x0600D6A6 RID: 54950 RVA: 0x00394498 File Offset: 0x00392698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258790, XrefRangeEnd = 258805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaletteDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6A7 RID: 54951 RVA: 0x0007296C File Offset: 0x00070B6C
		public PaletteDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170043F9 RID: 17401
		// (get) Token: 0x0600D6A8 RID: 54952 RVA: 0x003944D4 File Offset: 0x003926D4
		// (set) Token: 0x0600D6A9 RID: 54953 RVA: 0x00072975 File Offset: 0x00070B75
		public unsafe PaletteList _palettes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__palettes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__palettes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043FA RID: 17402
		// (get) Token: 0x0600D6AA RID: 54954 RVA: 0x00394504 File Offset: 0x00392704
		// (set) Token: 0x0600D6AB RID: 54955 RVA: 0x00072994 File Offset: 0x00070B94
		public unsafe PaletteTargetList _paletteTargets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__paletteTargets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteTargetList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__paletteTargets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043FB RID: 17403
		// (get) Token: 0x0600D6AC RID: 54956 RVA: 0x00394534 File Offset: 0x00392734
		// (set) Token: 0x0600D6AD RID: 54957 RVA: 0x000729B3 File Offset: 0x00070BB3
		public unsafe PaletteInventoryModel _paletteInventoryModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__paletteInventoryModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteInventoryModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__paletteInventoryModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043FC RID: 17404
		// (get) Token: 0x0600D6AE RID: 54958 RVA: 0x00394564 File Offset: 0x00392764
		// (set) Token: 0x0600D6AF RID: 54959 RVA: 0x000729D2 File Offset: 0x00070BD2
		public unsafe PediaDirector _pediaDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__pediaDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__pediaDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043FD RID: 17405
		// (get) Token: 0x0600D6B0 RID: 54960 RVA: 0x00394594 File Offset: 0x00392794
		// (set) Token: 0x0600D6B1 RID: 54961 RVA: 0x000729F1 File Offset: 0x00070BF1
		public unsafe RanchModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043FE RID: 17406
		// (get) Token: 0x0600D6B2 RID: 54962 RVA: 0x003945C4 File Offset: 0x003927C4
		// (set) Token: 0x0600D6B3 RID: 54963 RVA: 0x00072A10 File Offset: 0x00070C10
		public unsafe Dictionary<PaletteTarget, IPaletteApplicator> _applicators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__applicators);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<PaletteTarget, IPaletteApplicator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__applicators), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043FF RID: 17407
		// (get) Token: 0x0600D6B4 RID: 54964 RVA: 0x003945F4 File Offset: 0x003927F4
		// (set) Token: 0x0600D6B5 RID: 54965 RVA: 0x00072A2F File Offset: 0x00070C2F
		public unsafe Dictionary<string, Palette> _palettesByPediaId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__palettesByPediaId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Palette>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.NativeFieldInfoPtr__palettesByPediaId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008BEA RID: 35818
		private static readonly IntPtr NativeFieldInfoPtr__palettes;

		// Token: 0x04008BEB RID: 35819
		private static readonly IntPtr NativeFieldInfoPtr__paletteTargets;

		// Token: 0x04008BEC RID: 35820
		private static readonly IntPtr NativeFieldInfoPtr__paletteInventoryModel;

		// Token: 0x04008BED RID: 35821
		private static readonly IntPtr NativeFieldInfoPtr__pediaDirector;

		// Token: 0x04008BEE RID: 35822
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04008BEF RID: 35823
		private static readonly IntPtr NativeFieldInfoPtr__applicators;

		// Token: 0x04008BF0 RID: 35824
		private static readonly IntPtr NativeFieldInfoPtr__palettesByPediaId;

		// Token: 0x04008BF1 RID: 35825
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04008BF2 RID: 35826
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04008BF3 RID: 35827
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04008BF4 RID: 35828
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_DataModel_RanchModel_IParticipant_InitModel_Private_Virtual_Final_New_Void_RanchModel_0;

		// Token: 0x04008BF5 RID: 35829
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_DataModel_RanchModel_IParticipant_SetModel_Private_Virtual_Final_New_Void_RanchModel_0;

		// Token: 0x04008BF6 RID: 35830
		private static readonly IntPtr NativeMethodInfoPtr_InitForLevel_Public_Void_0;

		// Token: 0x04008BF7 RID: 35831
		private static readonly IntPtr NativeMethodInfoPtr_IsOwned_Public_Boolean_Palette_0;

		// Token: 0x04008BF8 RID: 35832
		private static readonly IntPtr NativeMethodInfoPtr_IsOwned_Public_Boolean_PediaEntry_0;

		// Token: 0x04008BF9 RID: 35833
		private static readonly IntPtr NativeMethodInfoPtr_IsOwnedByReferenceId_Public_Boolean_String_0;

		// Token: 0x04008BFA RID: 35834
		private static readonly IntPtr NativeMethodInfoPtr_SetOwned_Public_Boolean_Palette_0;

		// Token: 0x04008BFB RID: 35835
		private static readonly IntPtr NativeMethodInfoPtr_GetPalettesOwnedByPlayer_Public_Void_PaletteTarget_List_1_Palette_0;

		// Token: 0x04008BFC RID: 35836
		private static readonly IntPtr NativeMethodInfoPtr_DoesPlayerOwnAnyNonDefaultPalettes_Public_Boolean_PaletteTarget_0;

		// Token: 0x04008BFD RID: 35837
		private static readonly IntPtr NativeMethodInfoPtr_SetPalette_Public_Void_PaletteTarget_Palette_0;

		// Token: 0x04008BFE RID: 35838
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Void_ApplyPalette_0;

		// Token: 0x04008BFF RID: 35839
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Void_ApplyPalette_0;

		// Token: 0x04008C00 RID: 35840
		private static readonly IntPtr NativeMethodInfoPtr_GetPaletteForTarget_Public_Palette_PaletteTarget_0;

		// Token: 0x04008C01 RID: 35841
		private static readonly IntPtr NativeMethodInfoPtr_GetPaletteByPediaEntry_Public_Palette_PediaEntry_0;

		// Token: 0x04008C02 RID: 35842
		private static readonly IntPtr NativeMethodInfoPtr_GetPaletteByPediaEntry_Public_TPaletteType_PediaEntry_0;

		// Token: 0x04008C03 RID: 35843
		private static readonly IntPtr NativeMethodInfoPtr_GetAllAppliedPalettes_Public_IEnumerable_1_Palette_0;

		// Token: 0x04008C04 RID: 35844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001679 RID: 5753
		[ObfuscatedName("MonomiPark.SlimeRancher.Ranch.PaletteDirector+<>c__DisplayClass18_0")]
		public sealed class __c__DisplayClass18_0 : Il2CppSystem.Object
		{
			// Token: 0x06017E60 RID: 97888 RVA: 0x005A1878 File Offset: 0x0059FA78
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass18_0()
			{
				Il2CppClassPointerStore<PaletteDirector.__c__DisplayClass18_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr, "<>c__DisplayClass18_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteDirector.__c__DisplayClass18_0>.NativeClassPtr);
				PaletteDirector.__c__DisplayClass18_0.NativeFieldInfoPtr_defaultPalette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteDirector.__c__DisplayClass18_0>.NativeClassPtr, "defaultPalette");
				PaletteDirector.__c__DisplayClass18_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector.__c__DisplayClass18_0>.NativeClassPtr, 100689156);
				PaletteDirector.__c__DisplayClass18_0.NativeMethodInfoPtr__DoesPlayerOwnAnyNonDefaultPalettes_b__0_Internal_Boolean_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteDirector.__c__DisplayClass18_0>.NativeClassPtr, 100689157);
			}

			// Token: 0x06017E61 RID: 97889 RVA: 0x005A18E0 File Offset: 0x0059FAE0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass18_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteDirector.__c__DisplayClass18_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.__c__DisplayClass18_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017E62 RID: 97890 RVA: 0x005A191C File Offset: 0x0059FB1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258557, XrefRangeEnd = 258561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DoesPlayerOwnAnyNonDefaultPalettes_b__0(Palette palette)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(palette);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteDirector.__c__DisplayClass18_0.NativeMethodInfoPtr__DoesPlayerOwnAnyNonDefaultPalettes_b__0_Internal_Boolean_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017E63 RID: 97891 RVA: 0x000CA46F File Offset: 0x000C866F
			public __c__DisplayClass18_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007A9C RID: 31388
			// (get) Token: 0x06017E64 RID: 97892 RVA: 0x005A196C File Offset: 0x0059FB6C
			// (set) Token: 0x06017E65 RID: 97893 RVA: 0x000CA478 File Offset: 0x000C8678
			public unsafe Palette defaultPalette
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.__c__DisplayClass18_0.NativeFieldInfoPtr_defaultPalette);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Palette>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteDirector.__c__DisplayClass18_0.NativeFieldInfoPtr_defaultPalette), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F77C RID: 63356
			private static readonly IntPtr NativeFieldInfoPtr_defaultPalette;

			// Token: 0x0400F77D RID: 63357
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F77E RID: 63358
			private static readonly IntPtr NativeMethodInfoPtr__DoesPlayerOwnAnyNonDefaultPalettes_b__0_Internal_Boolean_Palette_0;
		}

		// Token: 0x0200167A RID: 5754
		private sealed class MethodInfoStoreGeneric_GetPaletteByPediaEntry_Public_TPaletteType_PediaEntry_0<TPaletteType>
		{
			// Token: 0x0400F77F RID: 63359
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PaletteDirector.NativeMethodInfoPtr_GetPaletteByPediaEntry_Public_TPaletteType_PediaEntry_0, Il2CppClassPointerStore<PaletteDirector>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPaletteType>.NativeClassPtr))
			}))));
		}
	}
}
