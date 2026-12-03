using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D36 RID: 3382
	public class ResearchDroneModel : PersistedDataModel<ResearchDroneModel, ResearchDroneV01>
	{
		// Token: 0x060117D1 RID: 71633 RVA: 0x0046AFA8 File Offset: 0x004691A8
		// Note: this type is marked as 'beforefieldinit'.
		static ResearchDroneModel()
		{
			Il2CppClassPointerStore<ResearchDroneModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ResearchDroneModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneModel>.NativeClassPtr);
			ResearchDroneModel.NativeFieldInfoPtr_read = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneModel>.NativeClassPtr, "read");
			ResearchDroneModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneModel>.NativeClassPtr, 100697743);
			ResearchDroneModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneModel>.NativeClassPtr, 100697744);
			ResearchDroneModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneModel>.NativeClassPtr, 100697745);
		}

		// Token: 0x060117D2 RID: 71634 RVA: 0x0046B028 File Offset: 0x00469228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351051, XrefRangeEnd = 351052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Push(ResearchDroneV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResearchDroneModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_ResearchDroneV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117D3 RID: 71635 RVA: 0x0046B078 File Offset: 0x00469278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351052, XrefRangeEnd = 351053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Pull(ResearchDroneV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResearchDroneModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_ResearchDroneV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117D4 RID: 71636 RVA: 0x0046B0C8 File Offset: 0x004692C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 351056, RefRangeEnd = 351058, XrefRangeStart = 351053, XrefRangeEnd = 351056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117D5 RID: 71637 RVA: 0x00095B16 File Offset: 0x00093D16
		public ResearchDroneModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A4D RID: 23117
		// (get) Token: 0x060117D6 RID: 71638 RVA: 0x0046B104 File Offset: 0x00469304
		// (set) Token: 0x060117D7 RID: 71639 RVA: 0x00095B1F File Offset: 0x00093D1F
		public unsafe bool read
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneModel.NativeFieldInfoPtr_read);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneModel.NativeFieldInfoPtr_read)) = value;
			}
		}

		// Token: 0x0400B5CE RID: 46542
		private static readonly IntPtr NativeFieldInfoPtr_read;

		// Token: 0x0400B5CF RID: 46543
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Virtual_Void_ResearchDroneV01_0;

		// Token: 0x0400B5D0 RID: 46544
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Virtual_Void_ResearchDroneV01_0;

		// Token: 0x0400B5D1 RID: 46545
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
