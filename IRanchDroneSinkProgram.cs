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
	// Token: 0x02000C0C RID: 3084
	public class IRanchDroneSinkProgram : Il2CppObjectBase
	{
		// Token: 0x0600FBFE RID: 64510 RVA: 0x0040B790 File Offset: 0x00409990
		// Note: this type is marked as 'beforefieldinit'.
		static IRanchDroneSinkProgram()
		{
			Il2CppClassPointerStore<IRanchDroneSinkProgram>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "IRanchDroneSinkProgram");
			IRanchDroneSinkProgram.NativeMethodInfoPtr_Relevancy_Public_Abstract_Virtual_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSinkProgram>.NativeClassPtr, 100694220);
			IRanchDroneSinkProgram.NativeMethodInfoPtr_GetAvailableSpace_Public_Abstract_Virtual_New_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSinkProgram>.NativeClassPtr, 100694221);
			IRanchDroneSinkProgram.NativeMethodInfoPtr_HasAvailableSpace_Public_Abstract_Virtual_New_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSinkProgram>.NativeClassPtr, 100694222);
			IRanchDroneSinkProgram.NativeMethodInfoPtr_FastForward_Public_Abstract_Virtual_New_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSinkProgram>.NativeClassPtr, 100694223);
			IRanchDroneSinkProgram.NativeMethodInfoPtr_GetTargetOrientations_Public_Abstract_Virtual_New_IEnumerable_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSinkProgram>.NativeClassPtr, 100694224);
		}

		// Token: 0x0600FBFF RID: 64511 RVA: 0x0040B81C File Offset: 0x00409A1C
		[CallerCount(0)]
		public unsafe virtual bool Relevancy(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneSinkProgram.NativeMethodInfoPtr_Relevancy_Public_Abstract_Virtual_New_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC00 RID: 64512 RVA: 0x0040B870 File Offset: 0x00409A70
		[CallerCount(0)]
		public unsafe virtual int GetAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneSinkProgram.NativeMethodInfoPtr_GetAvailableSpace_Public_Abstract_Virtual_New_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC01 RID: 64513 RVA: 0x0040B8C8 File Offset: 0x00409AC8
		[CallerCount(0)]
		public unsafe virtual bool HasAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneSinkProgram.NativeMethodInfoPtr_HasAvailableSpace_Public_Abstract_Virtual_New_Boolean_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC02 RID: 64514 RVA: 0x0040B920 File Offset: 0x00409B20
		[CallerCount(0)]
		public unsafe virtual IRanchDroneSinkProgram.FastForwardResponse FastForward(IdentifiableType groupID, bool groupOverflow, double endTime, int min)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(groupID);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref groupOverflow;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneSinkProgram.NativeMethodInfoPtr_FastForward_Public_Abstract_Virtual_New_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram.FastForwardResponse>(intPtr3) : null;
		}

		// Token: 0x0600FC03 RID: 64515 RVA: 0x0040B9A8 File Offset: 0x00409BA8
		[CallerCount(0)]
		public unsafe virtual IEnumerable<Orientation> GetTargetOrientations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneSinkProgram.NativeMethodInfoPtr_GetTargetOrientations_Public_Abstract_Virtual_New_IEnumerable_1_Orientation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x0600FC04 RID: 64516 RVA: 0x0008766A File Offset: 0x0008586A
		public IRanchDroneSinkProgram(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A3A1 RID: 41889
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Abstract_Virtual_New_Boolean_Boolean_0;

		// Token: 0x0400A3A2 RID: 41890
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSpace_Public_Abstract_Virtual_New_Int32_IdentifiableType_0;

		// Token: 0x0400A3A3 RID: 41891
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSpace_Public_Abstract_Virtual_New_Boolean_IdentifiableType_0;

		// Token: 0x0400A3A4 RID: 41892
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Abstract_Virtual_New_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0;

		// Token: 0x0400A3A5 RID: 41893
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Public_Abstract_Virtual_New_IEnumerable_1_Orientation_0;

		// Token: 0x02001799 RID: 6041
		public class FastForwardResponse : Object
		{
			// Token: 0x060193E1 RID: 103393 RVA: 0x005E4ED0 File Offset: 0x005E30D0
			// Note: this type is marked as 'beforefieldinit'.
			static FastForwardResponse()
			{
				Il2CppClassPointerStore<IRanchDroneSinkProgram.FastForwardResponse>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IRanchDroneSinkProgram>.NativeClassPtr, "FastForwardResponse");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IRanchDroneSinkProgram.FastForwardResponse>.NativeClassPtr);
				IRanchDroneSinkProgram.FastForwardResponse.NativeFieldInfoPtr_Deposits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRanchDroneSinkProgram.FastForwardResponse>.NativeClassPtr, "Deposits");
				IRanchDroneSinkProgram.FastForwardResponse.NativeFieldInfoPtr_Currency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRanchDroneSinkProgram.FastForwardResponse>.NativeClassPtr, "Currency");
				IRanchDroneSinkProgram.FastForwardResponse.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSinkProgram.FastForwardResponse>.NativeClassPtr, 100694225);
			}

			// Token: 0x060193E2 RID: 103394 RVA: 0x005E4F38 File Offset: 0x005E3138
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FastForwardResponse() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IRanchDroneSinkProgram.FastForwardResponse>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IRanchDroneSinkProgram.FastForwardResponse.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193E3 RID: 103395 RVA: 0x000D30BA File Offset: 0x000D12BA
			public FastForwardResponse(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700810B RID: 33035
			// (get) Token: 0x060193E4 RID: 103396 RVA: 0x005E4F74 File Offset: 0x005E3174
			// (set) Token: 0x060193E5 RID: 103397 RVA: 0x000D30C3 File Offset: 0x000D12C3
			public unsafe int Deposits
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRanchDroneSinkProgram.FastForwardResponse.NativeFieldInfoPtr_Deposits);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRanchDroneSinkProgram.FastForwardResponse.NativeFieldInfoPtr_Deposits)) = value;
				}
			}

			// Token: 0x1700810C RID: 33036
			// (get) Token: 0x060193E6 RID: 103398 RVA: 0x005E4F9C File Offset: 0x005E319C
			// (set) Token: 0x060193E7 RID: 103399 RVA: 0x000D30DE File Offset: 0x000D12DE
			public unsafe int Currency
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRanchDroneSinkProgram.FastForwardResponse.NativeFieldInfoPtr_Currency);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRanchDroneSinkProgram.FastForwardResponse.NativeFieldInfoPtr_Currency)) = value;
				}
			}

			// Token: 0x040104E3 RID: 66787
			private static readonly IntPtr NativeFieldInfoPtr_Deposits;

			// Token: 0x040104E4 RID: 66788
			private static readonly IntPtr NativeFieldInfoPtr_Currency;

			// Token: 0x040104E5 RID: 66789
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
