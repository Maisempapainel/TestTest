using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000450 RID: 1104
	public class ValidationExpectDisabledGameObject : SRBehaviour
	{
		// Token: 0x06005FCE RID: 24526 RVA: 0x00034363 File Offset: 0x00032563
		// Note: this type is marked as 'beforefieldinit'.
		static ValidationExpectDisabledGameObject()
		{
			Il2CppClassPointerStore<ValidationExpectDisabledGameObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "ValidationExpectDisabledGameObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValidationExpectDisabledGameObject>.NativeClassPtr);
			ValidationExpectDisabledGameObject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationExpectDisabledGameObject>.NativeClassPtr, 100675668);
		}

		// Token: 0x06005FCF RID: 24527 RVA: 0x0020EB38 File Offset: 0x0020CD38
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationExpectDisabledGameObject() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidationExpectDisabledGameObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationExpectDisabledGameObject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FD0 RID: 24528 RVA: 0x0003439C File Offset: 0x0003259C
		public ValidationExpectDisabledGameObject(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003E94 RID: 16020
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
