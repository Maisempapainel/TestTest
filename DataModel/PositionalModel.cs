using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D2C RID: 3372
	public class PositionalModel : Il2CppSystem.Object
	{
		// Token: 0x0601170F RID: 71439 RVA: 0x00467DB8 File Offset: 0x00465FB8
		// Note: this type is marked as 'beforefieldinit'.
		static PositionalModel()
		{
			Il2CppClassPointerStore<PositionalModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PositionalModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PositionalModel>.NativeClassPtr);
			PositionalModel.NativeFieldInfoPtr_pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalModel>.NativeClassPtr, "pos");
			PositionalModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalModel>.NativeClassPtr, 100697590);
		}

		// Token: 0x06011710 RID: 71440 RVA: 0x00467E10 File Offset: 0x00466010
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PositionalModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PositionalModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011711 RID: 71441 RVA: 0x000956E6 File Offset: 0x000938E6
		public PositionalModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A26 RID: 23078
		// (get) Token: 0x06011712 RID: 71442 RVA: 0x00467E4C File Offset: 0x0046604C
		// (set) Token: 0x06011713 RID: 71443 RVA: 0x000956EF File Offset: 0x000938EF
		public unsafe Vector3 pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalModel.NativeFieldInfoPtr_pos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalModel.NativeFieldInfoPtr_pos)) = value;
			}
		}

		// Token: 0x0400B540 RID: 46400
		private static readonly IntPtr NativeFieldInfoPtr_pos;

		// Token: 0x0400B541 RID: 46401
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
