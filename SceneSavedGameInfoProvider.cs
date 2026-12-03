using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000112 RID: 274
	public class SceneSavedGameInfoProvider : Il2CppSystem.Object
	{
		// Token: 0x06001872 RID: 6258 RVA: 0x0012B6D0 File Offset: 0x001298D0
		// Note: this type is marked as 'beforefieldinit'.
		static SceneSavedGameInfoProvider()
		{
			Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SceneSavedGameInfoProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr);
			SceneSavedGameInfoProvider.NativeFieldInfoPtr_gameSettingsDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr, "gameSettingsDirector");
			SceneSavedGameInfoProvider.NativeMethodInfoPtr__ctor_Public_Void_GameSettingsDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr, 100666078);
			SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetVersion_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr, 100666079);
			SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetWakeUpDestination_Public_Virtual_Final_New_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr, 100666080);
			SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetTarrEnabled_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr, 100666081);
			SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetFeralEnabled_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr, 100666082);
			SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetPlayerZone_Public_Virtual_Final_New_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr, 100666083);
			SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetSummaryGameEvents_Public_Virtual_Final_New_IEnumerable_1_IGameEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr, 100666084);
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0012B7A0 File Offset: 0x001299A0
		[CallerCount(445)]
		[CachedScanResults(RefRangeStart = 39416, RefRangeEnd = 39861, XrefRangeStart = 39416, XrefRangeEnd = 39861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneSavedGameInfoProvider(GameSettingsDirector gameSettingsDirector) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSavedGameInfoProvider>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameSettingsDirector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSavedGameInfoProvider.NativeMethodInfoPtr__ctor_Public_Void_GameSettingsDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0012B7EC File Offset: 0x001299EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60127, XrefRangeEnd = 60131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetVersion_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x0012B824 File Offset: 0x00129A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60131, XrefRangeEnd = 60135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector3 GetWakeUpDestination()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetWakeUpDestination_Public_Virtual_Final_New_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x0012B860 File Offset: 0x00129A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60135, XrefRangeEnd = 60136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetTarrEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetTarrEnabled_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x0012B89C File Offset: 0x00129A9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60136, XrefRangeEnd = 60137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetFeralEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetFeralEnabled_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0012B8D8 File Offset: 0x00129AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60137, XrefRangeEnd = 60140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ZoneDefinition GetPlayerZone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetPlayerZone_Public_Virtual_Final_New_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr3) : null;
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0012B918 File Offset: 0x00129B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60140, XrefRangeEnd = 60145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<IGameEvent> GetSummaryGameEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSavedGameInfoProvider.NativeMethodInfoPtr_GetSummaryGameEvents_Public_Virtual_Final_New_IEnumerable_1_IGameEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IGameEvent>>(intPtr3) : null;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0000EB7C File Offset: 0x0000CD7C
		public SceneSavedGameInfoProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x0012B958 File Offset: 0x00129B58
		// (set) Token: 0x0600187C RID: 6268 RVA: 0x0000EB85 File Offset: 0x0000CD85
		public unsafe GameSettingsDirector gameSettingsDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSavedGameInfoProvider.NativeFieldInfoPtr_gameSettingsDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSavedGameInfoProvider.NativeFieldInfoPtr_gameSettingsDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F7A RID: 3962
		private static readonly IntPtr NativeFieldInfoPtr_gameSettingsDirector;

		// Token: 0x04000F7B RID: 3963
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GameSettingsDirector_0;

		// Token: 0x04000F7C RID: 3964
		private static readonly IntPtr NativeMethodInfoPtr_GetVersion_Public_Virtual_Final_New_String_0;

		// Token: 0x04000F7D RID: 3965
		private static readonly IntPtr NativeMethodInfoPtr_GetWakeUpDestination_Public_Virtual_Final_New_Vector3_0;

		// Token: 0x04000F7E RID: 3966
		private static readonly IntPtr NativeMethodInfoPtr_GetTarrEnabled_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000F7F RID: 3967
		private static readonly IntPtr NativeMethodInfoPtr_GetFeralEnabled_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000F80 RID: 3968
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayerZone_Public_Virtual_Final_New_ZoneDefinition_0;

		// Token: 0x04000F81 RID: 3969
		private static readonly IntPtr NativeMethodInfoPtr_GetSummaryGameEvents_Public_Virtual_Final_New_IEnumerable_1_IGameEvent_0;
	}
}
