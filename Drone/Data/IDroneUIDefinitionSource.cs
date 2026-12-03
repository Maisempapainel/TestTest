using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A8 RID: 2216
	public class IDroneUIDefinitionSource : Il2CppObjectBase
	{
		// Token: 0x0600B3AE RID: 45998 RVA: 0x00324C6C File Offset: 0x00322E6C
		// Note: this type is marked as 'beforefieldinit'.
		static IDroneUIDefinitionSource()
		{
			Il2CppClassPointerStore<IDroneUIDefinitionSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "IDroneUIDefinitionSource");
			IDroneUIDefinitionSource.NativeMethodInfoPtr_get_QuantumCloudStorableTypes_Public_Abstract_Virtual_New_get_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneUIDefinitionSource>.NativeClassPtr, 100685359);
			IDroneUIDefinitionSource.NativeMethodInfoPtr_FindTargetDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskTargetType_DroneTaskTargetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneUIDefinitionSource>.NativeClassPtr, 100685360);
			IDroneUIDefinitionSource.NativeMethodInfoPtr_FindSourceDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneUIDefinitionSource>.NativeClassPtr, 100685361);
			IDroneUIDefinitionSource.NativeMethodInfoPtr_FindDestinationDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneUIDefinitionSource>.NativeClassPtr, 100685362);
		}

		// Token: 0x17003868 RID: 14440
		// (get) Token: 0x0600B3AF RID: 45999 RVA: 0x00324CE4 File Offset: 0x00322EE4
		public unsafe virtual IdentifiableTypeGroup QuantumCloudStorableTypes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneUIDefinitionSource.NativeMethodInfoPtr_get_QuantumCloudStorableTypes_Public_Abstract_Virtual_New_get_IdentifiableTypeGroup_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr3) : null;
			}
		}

		// Token: 0x0600B3B0 RID: 46000 RVA: 0x00324D30 File Offset: 0x00322F30
		[CallerCount(0)]
		public unsafe virtual IDroneUIProgramDefinition<DroneTaskTargetType> FindTargetDefinition(DroneTaskTargetType target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref target;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneUIDefinitionSource.NativeMethodInfoPtr_FindTargetDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskTargetType_DroneTaskTargetType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskTargetType>>(intPtr3) : null;
		}

		// Token: 0x0600B3B1 RID: 46001 RVA: 0x00324D88 File Offset: 0x00322F88
		[CallerCount(0)]
		public unsafe virtual IDroneUIProgramDefinition<DroneTaskSourceType> FindSourceDefinition(DroneTaskSourceType source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref source;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneUIDefinitionSource.NativeMethodInfoPtr_FindSourceDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSourceType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskSourceType>>(intPtr3) : null;
		}

		// Token: 0x0600B3B2 RID: 46002 RVA: 0x00324DE0 File Offset: 0x00322FE0
		[CallerCount(0)]
		public unsafe virtual IDroneUIProgramDefinition<DroneTaskSinkType> FindDestinationDefinition(DroneTaskSinkType destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref destination;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneUIDefinitionSource.NativeMethodInfoPtr_FindDestinationDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSinkType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskSinkType>>(intPtr3) : null;
		}

		// Token: 0x0600B3B3 RID: 46003 RVA: 0x0005FE15 File Offset: 0x0005E015
		public IDroneUIDefinitionSource(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040075AE RID: 30126
		private static readonly IntPtr NativeMethodInfoPtr_get_QuantumCloudStorableTypes_Public_Abstract_Virtual_New_get_IdentifiableTypeGroup_0;

		// Token: 0x040075AF RID: 30127
		private static readonly IntPtr NativeMethodInfoPtr_FindTargetDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskTargetType_DroneTaskTargetType_0;

		// Token: 0x040075B0 RID: 30128
		private static readonly IntPtr NativeMethodInfoPtr_FindSourceDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSourceType_0;

		// Token: 0x040075B1 RID: 30129
		private static readonly IntPtr NativeMethodInfoPtr_FindDestinationDefinition_Public_Abstract_Virtual_New_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSinkType_0;
	}
}
