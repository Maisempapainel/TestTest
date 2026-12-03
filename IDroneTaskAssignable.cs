using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C08 RID: 3080
	public class IDroneTaskAssignable : Il2CppObjectBase
	{
		// Token: 0x0600FBD2 RID: 64466 RVA: 0x0040A8F0 File Offset: 0x00408AF0
		// Note: this type is marked as 'beforefieldinit'.
		static IDroneTaskAssignable()
		{
			Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "IDroneTaskAssignable");
			IDroneTaskAssignable.NativeMethodInfoPtr_GetDroneType_Public_Abstract_Virtual_New_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694168);
			IDroneTaskAssignable.NativeMethodInfoPtr_GatherRanchPossibleTaskTargets_Public_Abstract_Virtual_New_List_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694169);
			IDroneTaskAssignable.NativeMethodInfoPtr_GatherExplorerPossibleTaskTargets_Public_Abstract_Virtual_New_List_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694170);
			IDroneTaskAssignable.NativeMethodInfoPtr_GatherRanchPossibleTaskSources_Public_Abstract_Virtual_New_List_1_DroneTaskSource_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694171);
			IDroneTaskAssignable.NativeMethodInfoPtr_GatherRanchPossibleTaskSinks_Public_Abstract_Virtual_New_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694172);
			IDroneTaskAssignable.NativeMethodInfoPtr_AssignRanchTask_Public_Abstract_Virtual_New_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694173);
			IDroneTaskAssignable.NativeMethodInfoPtr_AssignExplorerTask_Public_Abstract_Virtual_New_Void_DroneTaskTarget_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694174);
			IDroneTaskAssignable.NativeMethodInfoPtr_AssignCloudExtractionMode_Public_Abstract_Virtual_New_Void_Boolean_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694175);
			IDroneTaskAssignable.NativeMethodInfoPtr_add_OnDroneExtractionStateChanged_Public_Abstract_Virtual_New_add_Void_DroneExtractionStateDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694176);
			IDroneTaskAssignable.NativeMethodInfoPtr_remove_OnDroneExtractionStateChanged_Public_Abstract_Virtual_New_rem_Void_DroneExtractionStateDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694177);
			IDroneTaskAssignable.NativeMethodInfoPtr_GetCurrentTaskData_Public_Abstract_Virtual_New_DroneTaskData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, 100694178);
		}

		// Token: 0x0600FBD3 RID: 64467 RVA: 0x0040A9F4 File Offset: 0x00408BF4
		[CallerCount(0)]
		public unsafe virtual DroneType GetDroneType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_GetDroneType_Public_Abstract_Virtual_New_DroneType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FBD4 RID: 64468 RVA: 0x0040AA3C File Offset: 0x00408C3C
		[CallerCount(0)]
		public unsafe virtual List<DroneTaskTarget> GatherRanchPossibleTaskTargets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_GatherRanchPossibleTaskTargets_Public_Abstract_Virtual_New_List_1_DroneTaskTarget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskTarget>>(intPtr3) : null;
		}

		// Token: 0x0600FBD5 RID: 64469 RVA: 0x0040AA88 File Offset: 0x00408C88
		[CallerCount(0)]
		public unsafe virtual List<DroneTaskTarget> GatherExplorerPossibleTaskTargets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_GatherExplorerPossibleTaskTargets_Public_Abstract_Virtual_New_List_1_DroneTaskTarget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskTarget>>(intPtr3) : null;
		}

		// Token: 0x0600FBD6 RID: 64470 RVA: 0x0040AAD4 File Offset: 0x00408CD4
		[CallerCount(0)]
		public unsafe virtual List<DroneTaskSource> GatherRanchPossibleTaskSources(DroneTaskTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_GatherRanchPossibleTaskSources_Public_Abstract_Virtual_New_List_1_DroneTaskSource_DroneTaskTarget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskSource>>(intPtr3) : null;
		}

		// Token: 0x0600FBD7 RID: 64471 RVA: 0x0040AB30 File Offset: 0x00408D30
		[CallerCount(0)]
		public unsafe virtual List<DroneTaskSink> GatherRanchPossibleTaskSinks(DroneTaskTarget target, DroneTaskSourceType sourceType = DroneTaskSourceType.NONE)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_GatherRanchPossibleTaskSinks_Public_Abstract_Virtual_New_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskSink>>(intPtr3) : null;
		}

		// Token: 0x0600FBD8 RID: 64472 RVA: 0x0040AB9C File Offset: 0x00408D9C
		[CallerCount(0)]
		public unsafe virtual void AssignRanchTask(DroneTaskTarget target, DroneTaskSource source, DroneTaskSink sink, bool sendAnalytics = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sink);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sendAnalytics;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_AssignRanchTask_Public_Abstract_Virtual_New_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBD9 RID: 64473 RVA: 0x0040AC1C File Offset: 0x00408E1C
		[CallerCount(0)]
		public unsafe virtual void AssignExplorerTask(DroneTaskTarget target, bool sendAnalytics = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sendAnalytics;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_AssignExplorerTask_Public_Abstract_Virtual_New_Void_DroneTaskTarget_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBDA RID: 64474 RVA: 0x0040AC78 File Offset: 0x00408E78
		[CallerCount(0)]
		public unsafe virtual void AssignCloudExtractionMode(bool extracting, IdentifiableType type, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref extracting;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_AssignCloudExtractionMode_Public_Abstract_Virtual_New_Void_Boolean_IdentifiableType_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBDB RID: 64475 RVA: 0x0040ACE4 File Offset: 0x00408EE4
		[CallerCount(0)]
		public unsafe virtual void add_OnDroneExtractionStateChanged(IDroneTaskAssignable.DroneExtractionStateDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_add_OnDroneExtractionStateChanged_Public_Abstract_Virtual_New_add_Void_DroneExtractionStateDelegate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBDC RID: 64476 RVA: 0x0040AD34 File Offset: 0x00408F34
		[CallerCount(0)]
		public unsafe virtual void remove_OnDroneExtractionStateChanged(IDroneTaskAssignable.DroneExtractionStateDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_remove_OnDroneExtractionStateChanged_Public_Abstract_Virtual_New_rem_Void_DroneExtractionStateDelegate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBDD RID: 64477 RVA: 0x0040AD84 File Offset: 0x00408F84
		[CallerCount(0)]
		public unsafe virtual DroneTaskData GetCurrentTaskData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneTaskAssignable.NativeMethodInfoPtr_GetCurrentTaskData_Public_Abstract_Virtual_New_DroneTaskData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskData>(intPtr3) : null;
		}

		// Token: 0x0600FBDE RID: 64478 RVA: 0x00087646 File Offset: 0x00085846
		public IDroneTaskAssignable(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A37D RID: 41853
		private static readonly IntPtr NativeMethodInfoPtr_GetDroneType_Public_Abstract_Virtual_New_DroneType_0;

		// Token: 0x0400A37E RID: 41854
		private static readonly IntPtr NativeMethodInfoPtr_GatherRanchPossibleTaskTargets_Public_Abstract_Virtual_New_List_1_DroneTaskTarget_0;

		// Token: 0x0400A37F RID: 41855
		private static readonly IntPtr NativeMethodInfoPtr_GatherExplorerPossibleTaskTargets_Public_Abstract_Virtual_New_List_1_DroneTaskTarget_0;

		// Token: 0x0400A380 RID: 41856
		private static readonly IntPtr NativeMethodInfoPtr_GatherRanchPossibleTaskSources_Public_Abstract_Virtual_New_List_1_DroneTaskSource_DroneTaskTarget_0;

		// Token: 0x0400A381 RID: 41857
		private static readonly IntPtr NativeMethodInfoPtr_GatherRanchPossibleTaskSinks_Public_Abstract_Virtual_New_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0;

		// Token: 0x0400A382 RID: 41858
		private static readonly IntPtr NativeMethodInfoPtr_AssignRanchTask_Public_Abstract_Virtual_New_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_Boolean_0;

		// Token: 0x0400A383 RID: 41859
		private static readonly IntPtr NativeMethodInfoPtr_AssignExplorerTask_Public_Abstract_Virtual_New_Void_DroneTaskTarget_Boolean_0;

		// Token: 0x0400A384 RID: 41860
		private static readonly IntPtr NativeMethodInfoPtr_AssignCloudExtractionMode_Public_Abstract_Virtual_New_Void_Boolean_IdentifiableType_Int32_0;

		// Token: 0x0400A385 RID: 41861
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDroneExtractionStateChanged_Public_Abstract_Virtual_New_add_Void_DroneExtractionStateDelegate_0;

		// Token: 0x0400A386 RID: 41862
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDroneExtractionStateChanged_Public_Abstract_Virtual_New_rem_Void_DroneExtractionStateDelegate_0;

		// Token: 0x0400A387 RID: 41863
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTaskData_Public_Abstract_Virtual_New_DroneTaskData_0;

		// Token: 0x02001794 RID: 6036
		public sealed class DroneExtractionStateDelegate : MulticastDelegate
		{
			// Token: 0x060193BD RID: 103357 RVA: 0x005E4770 File Offset: 0x005E2970
			// Note: this type is marked as 'beforefieldinit'.
			static DroneExtractionStateDelegate()
			{
				Il2CppClassPointerStore<IDroneTaskAssignable.DroneExtractionStateDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IDroneTaskAssignable>.NativeClassPtr, "DroneExtractionStateDelegate");
				IDroneTaskAssignable.DroneExtractionStateDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable.DroneExtractionStateDelegate>.NativeClassPtr, 100694179);
				IDroneTaskAssignable.DroneExtractionStateDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable.DroneExtractionStateDelegate>.NativeClassPtr, 100694180);
				IDroneTaskAssignable.DroneExtractionStateDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_IdentifiableType_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable.DroneExtractionStateDelegate>.NativeClassPtr, 100694181);
				IDroneTaskAssignable.DroneExtractionStateDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneTaskAssignable.DroneExtractionStateDelegate>.NativeClassPtr, 100694182);
			}

			// Token: 0x060193BE RID: 103358 RVA: 0x005E47E4 File Offset: 0x005E29E4
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 319776, RefRangeEnd = 319783, XrefRangeStart = 319773, XrefRangeEnd = 319776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DroneExtractionStateDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IDroneTaskAssignable.DroneExtractionStateDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IDroneTaskAssignable.DroneExtractionStateDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193BF RID: 103359 RVA: 0x005E4840 File Offset: 0x005E2A40
			[CallerCount(0)]
			public unsafe void Invoke(bool extracting, IdentifiableType target, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref extracting;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IDroneTaskAssignable.DroneExtractionStateDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193C0 RID: 103360 RVA: 0x005E48A0 File Offset: 0x005E2AA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319783, XrefRangeEnd = 319788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(bool extracting, IdentifiableType target, int count, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref extracting;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IDroneTaskAssignable.DroneExtractionStateDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_IdentifiableType_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060193C1 RID: 103361 RVA: 0x005E4934 File Offset: 0x005E2B34
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IDroneTaskAssignable.DroneExtractionStateDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193C2 RID: 103362 RVA: 0x000D2FFA File Offset: 0x000D11FA
			public DroneExtractionStateDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060193C3 RID: 103363 RVA: 0x000D3003 File Offset: 0x000D1203
			public static implicit operator IDroneTaskAssignable.DroneExtractionStateDelegate(Action<bool, IdentifiableType, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<IDroneTaskAssignable.DroneExtractionStateDelegate>(A_0);
			}

			// Token: 0x060193C4 RID: 103364 RVA: 0x000D300B File Offset: 0x000D120B
			public static IDroneTaskAssignable.DroneExtractionStateDelegate operator +(IDroneTaskAssignable.DroneExtractionStateDelegate A_0, IDroneTaskAssignable.DroneExtractionStateDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<IDroneTaskAssignable.DroneExtractionStateDelegate>();
			}

			// Token: 0x060193C5 RID: 103365 RVA: 0x000D3019 File Offset: 0x000D1219
			public static IDroneTaskAssignable.DroneExtractionStateDelegate operator -(IDroneTaskAssignable.DroneExtractionStateDelegate A_0, IDroneTaskAssignable.DroneExtractionStateDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<IDroneTaskAssignable.DroneExtractionStateDelegate>();
				}
				return result;
			}

			// Token: 0x040104CF RID: 66767
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040104D0 RID: 66768
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_IdentifiableType_Int32_0;

			// Token: 0x040104D1 RID: 66769
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_IdentifiableType_Int32_AsyncCallback_Object_0;

			// Token: 0x040104D2 RID: 66770
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
