using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Platform;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B36 RID: 2870
	public class OptionsDirector : SRBehaviour
	{
		// Token: 0x0600EB7E RID: 60286 RVA: 0x003D64AC File Offset: 0x003D46AC
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsDirector()
		{
			Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionsDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr);
			OptionsDirector.NativeFieldInfoPtr_ScreenResolutionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "ScreenResolutionChanged");
			OptionsDirector.NativeFieldInfoPtr__optionsItemDefinitionsProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_optionsItemDefinitionsProvider");
			OptionsDirector.NativeFieldInfoPtr__enableVsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_enableVsync");
			OptionsDirector.NativeFieldInfoPtr__targetFrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_targetFrameRate");
			OptionsDirector.NativeFieldInfoPtr__skinWeightsQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_skinWeightsQuality");
			OptionsDirector.NativeFieldInfoPtr__particlesQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_particlesQuality");
			OptionsDirector.NativeFieldInfoPtr__textureQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_textureQuality");
			OptionsDirector.NativeFieldInfoPtr__optionsModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_optionsModel");
			OptionsDirector.NativeFieldInfoPtr__optionsItemDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_optionsItemDefinitions");
			OptionsDirector.NativeFieldInfoPtr__runtimeOptionsLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "_runtimeOptionsLists");
			OptionsDirector.NativeFieldInfoPtr_ScreenWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "ScreenWidth");
			OptionsDirector.NativeFieldInfoPtr_ScreenHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "ScreenHeight");
			OptionsDirector.NativeFieldInfoPtr_FullscreenMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "FullscreenMode");
			OptionsDirector.NativeMethodInfoPtr_add_ScreenResolutionChanged_Public_add_Void_OnScreenResolutionChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692307);
			OptionsDirector.NativeMethodInfoPtr_remove_ScreenResolutionChanged_Public_rem_Void_OnScreenResolutionChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692308);
			OptionsDirector.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692309);
			OptionsDirector.NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692310);
			OptionsDirector.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692311);
			OptionsDirector.NativeMethodInfoPtr_OnDisable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692312);
			OptionsDirector.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692313);
			OptionsDirector.NativeMethodInfoPtr_UnregisterCallbacks_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692314);
			OptionsDirector.NativeMethodInfoPtr_ResetProfile_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692315);
			OptionsDirector.NativeMethodInfoPtr_GetOptionsModel_Public_OptionsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692316);
			OptionsDirector.NativeMethodInfoPtr_GetRuntimeOptionsListFor_Public_RuntimeOptionsItemList_OptionsItemDefinitionList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692317);
			OptionsDirector.NativeMethodInfoPtr_SetVsync_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692318);
			OptionsDirector.NativeMethodInfoPtr_SetTargetFrameRate_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692319);
			OptionsDirector.NativeMethodInfoPtr_SetSkinWeightsQuality_Private_Void_QualityLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692320);
			OptionsDirector.NativeMethodInfoPtr_SetParticlesQuality_Private_Void_QualityLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692321);
			OptionsDirector.NativeMethodInfoPtr_SetTextureQuality_Private_Void_QualityLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692322);
			OptionsDirector.NativeMethodInfoPtr_PushSettings_Public_Void_OptionsV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692323);
			OptionsDirector.NativeMethodInfoPtr_PullSettings_Public_Void_OptionsV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692324);
			OptionsDirector.NativeMethodInfoPtr_HasChangedOption_Public_Boolean_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692325);
			OptionsDirector.NativeMethodInfoPtr_UpdateVsync_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692326);
			OptionsDirector.NativeMethodInfoPtr_SetScreenResolution_Public_Void_Int32_Int32_FullScreenMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692327);
			OptionsDirector.NativeMethodInfoPtr_ResetScreenResolution_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692328);
			OptionsDirector.NativeMethodInfoPtr_OnApplicationFocus_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692329);
			OptionsDirector.NativeMethodInfoPtr_GetConflictsForBinding_Public_IEnumerable_1_ControlRebindOptionsItemModel_ControlRebindOptionsItemModel_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692330);
			OptionsDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, 100692331);
		}

		// Token: 0x0600EB7F RID: 60287 RVA: 0x003D67D4 File Offset: 0x003D49D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 304678, RefRangeEnd = 304679, XrefRangeStart = 304674, XrefRangeEnd = 304678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ScreenResolutionChanged(OptionsDirector.OnScreenResolutionChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_add_ScreenResolutionChanged_Public_add_Void_OnScreenResolutionChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB80 RID: 60288 RVA: 0x003D6818 File Offset: 0x003D4A18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 304683, RefRangeEnd = 304685, XrefRangeStart = 304679, XrefRangeEnd = 304683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ScreenResolutionChanged(OptionsDirector.OnScreenResolutionChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_remove_ScreenResolutionChanged_Public_rem_Void_OnScreenResolutionChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB81 RID: 60289 RVA: 0x003D685C File Offset: 0x003D4A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304685, XrefRangeEnd = 304706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB82 RID: 60290 RVA: 0x003D6890 File Offset: 0x003D4A90
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref scene;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB83 RID: 60291 RVA: 0x003D68DC File Offset: 0x003D4ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304706, XrefRangeEnd = 304758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB84 RID: 60292 RVA: 0x003D6910 File Offset: 0x003D4B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304758, XrefRangeEnd = 304759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_OnDisable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB85 RID: 60293 RVA: 0x003D6944 File Offset: 0x003D4B44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304759, XrefRangeEnd = 304770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB86 RID: 60294 RVA: 0x003D6978 File Offset: 0x003D4B78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 304812, RefRangeEnd = 304814, XrefRangeStart = 304770, XrefRangeEnd = 304812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterCallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_UnregisterCallbacks_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB87 RID: 60295 RVA: 0x003D69AC File Offset: 0x003D4BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304814, XrefRangeEnd = 304816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetProfile()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_ResetProfile_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB88 RID: 60296 RVA: 0x003D69E0 File Offset: 0x003D4BE0
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsModel GetOptionsModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_GetOptionsModel_Public_OptionsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsModel>(intPtr3) : null;
		}

		// Token: 0x0600EB89 RID: 60297 RVA: 0x003D6A20 File Offset: 0x003D4C20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 304846, RefRangeEnd = 304847, XrefRangeStart = 304816, XrefRangeEnd = 304846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeOptionsItemList GetRuntimeOptionsListFor(OptionsItemDefinitionList list)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_GetRuntimeOptionsListFor_Public_RuntimeOptionsItemList_OptionsItemDefinitionList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeOptionsItemList>(intPtr3) : null;
		}

		// Token: 0x0600EB8A RID: 60298 RVA: 0x003D6A70 File Offset: 0x003D4C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304847, XrefRangeEnd = 304848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVsync(bool enableVSync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref enableVSync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_SetVsync_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB8B RID: 60299 RVA: 0x003D6AB0 File Offset: 0x003D4CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304848, XrefRangeEnd = 304852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTargetFrameRate(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_SetTargetFrameRate_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB8C RID: 60300 RVA: 0x003D6AF0 File Offset: 0x003D4CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304852, XrefRangeEnd = 304864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSkinWeightsQuality(Il2CppMonomiPark.ScriptedValue.QualityLevel quality)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref quality;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_SetSkinWeightsQuality_Private_Void_QualityLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB8D RID: 60301 RVA: 0x003D6B30 File Offset: 0x003D4D30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304864, XrefRangeEnd = 304875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticlesQuality(Il2CppMonomiPark.ScriptedValue.QualityLevel quality)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref quality;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_SetParticlesQuality_Private_Void_QualityLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB8E RID: 60302 RVA: 0x003D6B70 File Offset: 0x003D4D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304875, XrefRangeEnd = 304885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureQuality(Il2CppMonomiPark.ScriptedValue.QualityLevel quality)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref quality;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_SetTextureQuality_Private_Void_QualityLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB8F RID: 60303 RVA: 0x003D6BB0 File Offset: 0x003D4DB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 304886, RefRangeEnd = 304887, XrefRangeStart = 304885, XrefRangeEnd = 304886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushSettings(OptionsV02 optionsData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_PushSettings_Public_Void_OptionsV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB90 RID: 60304 RVA: 0x003D6BF4 File Offset: 0x003D4DF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 304888, RefRangeEnd = 304889, XrefRangeStart = 304887, XrefRangeEnd = 304888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PullSettings(OptionsV02 optionsData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_PullSettings_Public_Void_OptionsV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB91 RID: 60305 RVA: 0x003D6C38 File Offset: 0x003D4E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304889, XrefRangeEnd = 304892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasChangedOption(OptionsItemDefinition option)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_HasChangedOption_Public_Boolean_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EB92 RID: 60306 RVA: 0x003D6C88 File Offset: 0x003D4E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304892, XrefRangeEnd = 304897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateVsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_UpdateVsync_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB93 RID: 60307 RVA: 0x003D6CBC File Offset: 0x003D4EBC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 304903, RefRangeEnd = 304907, XrefRangeStart = 304897, XrefRangeEnd = 304903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScreenResolution(int width, int height, FullScreenMode fullScreen)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref width;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fullScreen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_SetScreenResolution_Public_Void_Int32_Int32_FullScreenMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB94 RID: 60308 RVA: 0x003D6D18 File Offset: 0x003D4F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304907, XrefRangeEnd = 304908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetScreenResolution()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_ResetScreenResolution_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB95 RID: 60309 RVA: 0x003D6D4C File Offset: 0x003D4F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304908, XrefRangeEnd = 304909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationFocus(bool focus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref focus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_OnApplicationFocus_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB96 RID: 60310 RVA: 0x003D6D8C File Offset: 0x003D4F8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 304929, RefRangeEnd = 304930, XrefRangeStart = 304909, XrefRangeEnd = 304929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<ControlRebindOptionsItemModel> GetConflictsForBinding(ControlRebindOptionsItemModel bindingToChange, InputBinding selectedBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(bindingToChange);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(selectedBinding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr_GetConflictsForBinding_Public_IEnumerable_1_ControlRebindOptionsItemModel_ControlRebindOptionsItemModel_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ControlRebindOptionsItemModel>>(intPtr3) : null;
		}

		// Token: 0x0600EB97 RID: 60311 RVA: 0x003D6DF4 File Offset: 0x003D4FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304930, XrefRangeEnd = 304938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB98 RID: 60312 RVA: 0x0007EB65 File Offset: 0x0007CD65
		public OptionsDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BC9 RID: 19401
		// (get) Token: 0x0600EB99 RID: 60313 RVA: 0x003D6E30 File Offset: 0x003D5030
		// (set) Token: 0x0600EB9A RID: 60314 RVA: 0x0007EB6E File Offset: 0x0007CD6E
		public unsafe OptionsDirector.OnScreenResolutionChangedDelegate ScreenResolutionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr_ScreenResolutionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsDirector.OnScreenResolutionChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr_ScreenResolutionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BCA RID: 19402
		// (get) Token: 0x0600EB9B RID: 60315 RVA: 0x003D6E60 File Offset: 0x003D5060
		// (set) Token: 0x0600EB9C RID: 60316 RVA: 0x0007EB8D File Offset: 0x0007CD8D
		public unsafe PlatformOptionsItemListProvider _optionsItemDefinitionsProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__optionsItemDefinitionsProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlatformOptionsItemListProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__optionsItemDefinitionsProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BCB RID: 19403
		// (get) Token: 0x0600EB9D RID: 60317 RVA: 0x003D6E90 File Offset: 0x003D5090
		// (set) Token: 0x0600EB9E RID: 60318 RVA: 0x0007EBAC File Offset: 0x0007CDAC
		public unsafe ScriptedBool _enableVsync
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__enableVsync);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__enableVsync), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BCC RID: 19404
		// (get) Token: 0x0600EB9F RID: 60319 RVA: 0x003D6EC0 File Offset: 0x003D50C0
		// (set) Token: 0x0600EBA0 RID: 60320 RVA: 0x0007EBCB File Offset: 0x0007CDCB
		public unsafe ScriptedInt _targetFrameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__targetFrameRate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedInt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__targetFrameRate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BCD RID: 19405
		// (get) Token: 0x0600EBA1 RID: 60321 RVA: 0x003D6EF0 File Offset: 0x003D50F0
		// (set) Token: 0x0600EBA2 RID: 60322 RVA: 0x0007EBEA File Offset: 0x0007CDEA
		public unsafe ScriptedQuality _skinWeightsQuality
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__skinWeightsQuality);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedQuality>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__skinWeightsQuality), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BCE RID: 19406
		// (get) Token: 0x0600EBA3 RID: 60323 RVA: 0x003D6F20 File Offset: 0x003D5120
		// (set) Token: 0x0600EBA4 RID: 60324 RVA: 0x0007EC09 File Offset: 0x0007CE09
		public unsafe ScriptedQuality _particlesQuality
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__particlesQuality);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedQuality>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__particlesQuality), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BCF RID: 19407
		// (get) Token: 0x0600EBA5 RID: 60325 RVA: 0x003D6F50 File Offset: 0x003D5150
		// (set) Token: 0x0600EBA6 RID: 60326 RVA: 0x0007EC28 File Offset: 0x0007CE28
		public unsafe ScriptedQuality _textureQuality
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__textureQuality);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedQuality>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__textureQuality), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BD0 RID: 19408
		// (get) Token: 0x0600EBA7 RID: 60327 RVA: 0x003D6F80 File Offset: 0x003D5180
		// (set) Token: 0x0600EBA8 RID: 60328 RVA: 0x0007EC47 File Offset: 0x0007CE47
		public unsafe OptionsModel _optionsModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__optionsModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__optionsModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BD1 RID: 19409
		// (get) Token: 0x0600EBA9 RID: 60329 RVA: 0x003D6FB0 File Offset: 0x003D51B0
		// (set) Token: 0x0600EBAA RID: 60330 RVA: 0x0007EC66 File Offset: 0x0007CE66
		public unsafe OptionsItemDefinitionList _optionsItemDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__optionsItemDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsItemDefinitionList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__optionsItemDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BD2 RID: 19410
		// (get) Token: 0x0600EBAB RID: 60331 RVA: 0x003D6FE0 File Offset: 0x003D51E0
		// (set) Token: 0x0600EBAC RID: 60332 RVA: 0x0007EC85 File Offset: 0x0007CE85
		public unsafe Dictionary<string, RuntimeOptionsItemList> _runtimeOptionsLists
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__runtimeOptionsLists);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, RuntimeOptionsItemList>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr__runtimeOptionsLists), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BD3 RID: 19411
		// (get) Token: 0x0600EBAD RID: 60333 RVA: 0x003D7010 File Offset: 0x003D5210
		// (set) Token: 0x0600EBAE RID: 60334 RVA: 0x0007ECA4 File Offset: 0x0007CEA4
		public unsafe int ScreenWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr_ScreenWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr_ScreenWidth)) = value;
			}
		}

		// Token: 0x17004BD4 RID: 19412
		// (get) Token: 0x0600EBAF RID: 60335 RVA: 0x003D7038 File Offset: 0x003D5238
		// (set) Token: 0x0600EBB0 RID: 60336 RVA: 0x0007ECBF File Offset: 0x0007CEBF
		public unsafe int ScreenHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr_ScreenHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr_ScreenHeight)) = value;
			}
		}

		// Token: 0x17004BD5 RID: 19413
		// (get) Token: 0x0600EBB1 RID: 60337 RVA: 0x003D7060 File Offset: 0x003D5260
		// (set) Token: 0x0600EBB2 RID: 60338 RVA: 0x0007ECDA File Offset: 0x0007CEDA
		public unsafe FullScreenMode FullscreenMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr_FullscreenMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.NativeFieldInfoPtr_FullscreenMode)) = value;
			}
		}

		// Token: 0x040098DC RID: 39132
		private static readonly IntPtr NativeFieldInfoPtr_ScreenResolutionChanged;

		// Token: 0x040098DD RID: 39133
		private static readonly IntPtr NativeFieldInfoPtr__optionsItemDefinitionsProvider;

		// Token: 0x040098DE RID: 39134
		private static readonly IntPtr NativeFieldInfoPtr__enableVsync;

		// Token: 0x040098DF RID: 39135
		private static readonly IntPtr NativeFieldInfoPtr__targetFrameRate;

		// Token: 0x040098E0 RID: 39136
		private static readonly IntPtr NativeFieldInfoPtr__skinWeightsQuality;

		// Token: 0x040098E1 RID: 39137
		private static readonly IntPtr NativeFieldInfoPtr__particlesQuality;

		// Token: 0x040098E2 RID: 39138
		private static readonly IntPtr NativeFieldInfoPtr__textureQuality;

		// Token: 0x040098E3 RID: 39139
		private static readonly IntPtr NativeFieldInfoPtr__optionsModel;

		// Token: 0x040098E4 RID: 39140
		private static readonly IntPtr NativeFieldInfoPtr__optionsItemDefinitions;

		// Token: 0x040098E5 RID: 39141
		private static readonly IntPtr NativeFieldInfoPtr__runtimeOptionsLists;

		// Token: 0x040098E6 RID: 39142
		private static readonly IntPtr NativeFieldInfoPtr_ScreenWidth;

		// Token: 0x040098E7 RID: 39143
		private static readonly IntPtr NativeFieldInfoPtr_ScreenHeight;

		// Token: 0x040098E8 RID: 39144
		private static readonly IntPtr NativeFieldInfoPtr_FullscreenMode;

		// Token: 0x040098E9 RID: 39145
		private static readonly IntPtr NativeMethodInfoPtr_add_ScreenResolutionChanged_Public_add_Void_OnScreenResolutionChangedDelegate_0;

		// Token: 0x040098EA RID: 39146
		private static readonly IntPtr NativeMethodInfoPtr_remove_ScreenResolutionChanged_Public_rem_Void_OnScreenResolutionChangedDelegate_0;

		// Token: 0x040098EB RID: 39147
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x040098EC RID: 39148
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0;

		// Token: 0x040098ED RID: 39149
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x040098EE RID: 39150
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Public_Void_0;

		// Token: 0x040098EF RID: 39151
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x040098F0 RID: 39152
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallbacks_Private_Void_0;

		// Token: 0x040098F1 RID: 39153
		private static readonly IntPtr NativeMethodInfoPtr_ResetProfile_Public_Void_0;

		// Token: 0x040098F2 RID: 39154
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsModel_Public_OptionsModel_0;

		// Token: 0x040098F3 RID: 39155
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeOptionsListFor_Public_RuntimeOptionsItemList_OptionsItemDefinitionList_0;

		// Token: 0x040098F4 RID: 39156
		private static readonly IntPtr NativeMethodInfoPtr_SetVsync_Private_Void_Boolean_0;

		// Token: 0x040098F5 RID: 39157
		private static readonly IntPtr NativeMethodInfoPtr_SetTargetFrameRate_Private_Void_Int32_0;

		// Token: 0x040098F6 RID: 39158
		private static readonly IntPtr NativeMethodInfoPtr_SetSkinWeightsQuality_Private_Void_QualityLevel_0;

		// Token: 0x040098F7 RID: 39159
		private static readonly IntPtr NativeMethodInfoPtr_SetParticlesQuality_Private_Void_QualityLevel_0;

		// Token: 0x040098F8 RID: 39160
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureQuality_Private_Void_QualityLevel_0;

		// Token: 0x040098F9 RID: 39161
		private static readonly IntPtr NativeMethodInfoPtr_PushSettings_Public_Void_OptionsV02_0;

		// Token: 0x040098FA RID: 39162
		private static readonly IntPtr NativeMethodInfoPtr_PullSettings_Public_Void_OptionsV02_0;

		// Token: 0x040098FB RID: 39163
		private static readonly IntPtr NativeMethodInfoPtr_HasChangedOption_Public_Boolean_OptionsItemDefinition_0;

		// Token: 0x040098FC RID: 39164
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVsync_Public_Void_0;

		// Token: 0x040098FD RID: 39165
		private static readonly IntPtr NativeMethodInfoPtr_SetScreenResolution_Public_Void_Int32_Int32_FullScreenMode_0;

		// Token: 0x040098FE RID: 39166
		private static readonly IntPtr NativeMethodInfoPtr_ResetScreenResolution_Public_Void_0;

		// Token: 0x040098FF RID: 39167
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationFocus_Public_Void_Boolean_0;

		// Token: 0x04009900 RID: 39168
		private static readonly IntPtr NativeMethodInfoPtr_GetConflictsForBinding_Public_IEnumerable_1_ControlRebindOptionsItemModel_ControlRebindOptionsItemModel_InputBinding_0;

		// Token: 0x04009901 RID: 39169
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200171C RID: 5916
		public sealed class OnScreenResolutionChangedDelegate : MulticastDelegate
		{
			// Token: 0x06018F78 RID: 102264 RVA: 0x005D85E8 File Offset: 0x005D67E8
			// Note: this type is marked as 'beforefieldinit'.
			static OnScreenResolutionChangedDelegate()
			{
				Il2CppClassPointerStore<OptionsDirector.OnScreenResolutionChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "OnScreenResolutionChangedDelegate");
				OptionsDirector.OnScreenResolutionChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector.OnScreenResolutionChangedDelegate>.NativeClassPtr, 100692332);
				OptionsDirector.OnScreenResolutionChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_FullScreenMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector.OnScreenResolutionChangedDelegate>.NativeClassPtr, 100692333);
				OptionsDirector.OnScreenResolutionChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_FullScreenMode_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector.OnScreenResolutionChangedDelegate>.NativeClassPtr, 100692334);
				OptionsDirector.OnScreenResolutionChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector.OnScreenResolutionChangedDelegate>.NativeClassPtr, 100692335);
			}

			// Token: 0x06018F79 RID: 102265 RVA: 0x005D865C File Offset: 0x005D685C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 304662, RefRangeEnd = 304665, XrefRangeStart = 304659, XrefRangeEnd = 304662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnScreenResolutionChangedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsDirector.OnScreenResolutionChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.OnScreenResolutionChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F7A RID: 102266 RVA: 0x005D86B8 File Offset: 0x005D68B8
			[CallerCount(0)]
			public unsafe void Invoke(int width, int height, FullScreenMode fullscreen)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref width;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fullscreen;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.OnScreenResolutionChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_FullScreenMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F7B RID: 102267 RVA: 0x005D8714 File Offset: 0x005D6914
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304665, XrefRangeEnd = 304673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(int width, int height, FullScreenMode fullscreen, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref width;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fullscreen;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.OnScreenResolutionChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_FullScreenMode_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06018F7C RID: 102268 RVA: 0x005D87A4 File Offset: 0x005D69A4
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.OnScreenResolutionChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F7D RID: 102269 RVA: 0x000D0DB1 File Offset: 0x000CEFB1
			public OnScreenResolutionChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06018F7E RID: 102270 RVA: 0x000D0DBA File Offset: 0x000CEFBA
			public static implicit operator OptionsDirector.OnScreenResolutionChangedDelegate(Action<int, int, FullScreenMode> A_0)
			{
				return DelegateSupport.ConvertDelegate<OptionsDirector.OnScreenResolutionChangedDelegate>(A_0);
			}

			// Token: 0x06018F7F RID: 102271 RVA: 0x000D0DC2 File Offset: 0x000CEFC2
			public static OptionsDirector.OnScreenResolutionChangedDelegate operator +(OptionsDirector.OnScreenResolutionChangedDelegate A_0, OptionsDirector.OnScreenResolutionChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<OptionsDirector.OnScreenResolutionChangedDelegate>();
			}

			// Token: 0x06018F80 RID: 102272 RVA: 0x000D0DD0 File Offset: 0x000CEFD0
			public static OptionsDirector.OnScreenResolutionChangedDelegate operator -(OptionsDirector.OnScreenResolutionChangedDelegate A_0, OptionsDirector.OnScreenResolutionChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<OptionsDirector.OnScreenResolutionChangedDelegate>();
				}
				return result;
			}

			// Token: 0x0401025A RID: 66138
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0401025B RID: 66139
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_FullScreenMode_0;

			// Token: 0x0401025C RID: 66140
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_FullScreenMode_AsyncCallback_Object_0;

			// Token: 0x0401025D RID: 66141
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200171D RID: 5917
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.OptionsDirector+<>c__DisplayClass37_0")]
		public sealed class __c__DisplayClass37_0 : Il2CppSystem.Object
		{
			// Token: 0x06018F81 RID: 102273 RVA: 0x005D87E8 File Offset: 0x005D69E8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass37_0()
			{
				Il2CppClassPointerStore<OptionsDirector.__c__DisplayClass37_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsDirector>.NativeClassPtr, "<>c__DisplayClass37_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsDirector.__c__DisplayClass37_0>.NativeClassPtr);
				OptionsDirector.__c__DisplayClass37_0.NativeFieldInfoPtr_bindingToChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector.__c__DisplayClass37_0>.NativeClassPtr, "bindingToChange");
				OptionsDirector.__c__DisplayClass37_0.NativeFieldInfoPtr_selectedBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDirector.__c__DisplayClass37_0>.NativeClassPtr, "selectedBinding");
				OptionsDirector.__c__DisplayClass37_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector.__c__DisplayClass37_0>.NativeClassPtr, 100692336);
				OptionsDirector.__c__DisplayClass37_0.NativeMethodInfoPtr__GetConflictsForBinding_b__0_Internal_Boolean_ControlRebindOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDirector.__c__DisplayClass37_0>.NativeClassPtr, 100692337);
			}

			// Token: 0x06018F82 RID: 102274 RVA: 0x005D8864 File Offset: 0x005D6A64
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass37_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsDirector.__c__DisplayClass37_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.__c__DisplayClass37_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F83 RID: 102275 RVA: 0x005D88A0 File Offset: 0x005D6AA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304673, XrefRangeEnd = 304674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetConflictsForBinding_b__0(ControlRebindOptionsItemModel controlModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controlModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDirector.__c__DisplayClass37_0.NativeMethodInfoPtr__GetConflictsForBinding_b__0_Internal_Boolean_ControlRebindOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018F84 RID: 102276 RVA: 0x000D0DE1 File Offset: 0x000CEFE1
			public __c__DisplayClass37_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FF0 RID: 32752
			// (get) Token: 0x06018F85 RID: 102277 RVA: 0x005D88F0 File Offset: 0x005D6AF0
			// (set) Token: 0x06018F86 RID: 102278 RVA: 0x000D0DEA File Offset: 0x000CEFEA
			public unsafe ControlRebindOptionsItemModel bindingToChange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.__c__DisplayClass37_0.NativeFieldInfoPtr_bindingToChange);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ControlRebindOptionsItemModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.__c__DisplayClass37_0.NativeFieldInfoPtr_bindingToChange), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FF1 RID: 32753
			// (get) Token: 0x06018F87 RID: 102279 RVA: 0x005D8920 File Offset: 0x005D6B20
			// (set) Token: 0x06018F88 RID: 102280 RVA: 0x000D0E09 File Offset: 0x000CF009
			public InputBinding selectedBinding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.__c__DisplayClass37_0.NativeFieldInfoPtr_selectedBinding);
					return new InputBinding(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDirector.__c__DisplayClass37_0.NativeFieldInfoPtr_selectedBinding), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0401025E RID: 66142
			private static readonly IntPtr NativeFieldInfoPtr_bindingToChange;

			// Token: 0x0401025F RID: 66143
			private static readonly IntPtr NativeFieldInfoPtr_selectedBinding;

			// Token: 0x04010260 RID: 66144
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010261 RID: 66145
			private static readonly IntPtr NativeMethodInfoPtr__GetConflictsForBinding_b__0_Internal_Boolean_ControlRebindOptionsItemModel_0;
		}
	}
}
