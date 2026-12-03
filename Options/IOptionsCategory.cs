using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B2E RID: 2862
	public class IOptionsCategory : Il2CppObjectBase
	{
		// Token: 0x0600EB30 RID: 60208 RVA: 0x003D5100 File Offset: 0x003D3300
		// Note: this type is marked as 'beforefieldinit'.
		static IOptionsCategory()
		{
			Il2CppClassPointerStore<IOptionsCategory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "IOptionsCategory");
			IOptionsCategory.NativeMethodInfoPtr_get_Title_Public_Abstract_Virtual_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsCategory>.NativeClassPtr, 100692237);
			IOptionsCategory.NativeMethodInfoPtr_get_Icon_Public_Abstract_Virtual_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsCategory>.NativeClassPtr, 100692238);
			IOptionsCategory.NativeMethodInfoPtr_CheckIsActive_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsCategory>.NativeClassPtr, 100692239);
		}

		// Token: 0x17004BB5 RID: 19381
		// (get) Token: 0x0600EB31 RID: 60209 RVA: 0x003D5164 File Offset: 0x003D3364
		public unsafe virtual LocalizedString Title
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsCategory.NativeMethodInfoPtr_get_Title_Public_Abstract_Virtual_New_get_LocalizedString_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17004BB6 RID: 19382
		// (get) Token: 0x0600EB32 RID: 60210 RVA: 0x003D51B0 File Offset: 0x003D33B0
		public unsafe virtual Sprite Icon
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsCategory.NativeMethodInfoPtr_get_Icon_Public_Abstract_Virtual_New_get_Sprite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x0600EB33 RID: 60211 RVA: 0x003D51FC File Offset: 0x003D33FC
		[CallerCount(0)]
		public unsafe virtual bool CheckIsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsCategory.NativeMethodInfoPtr_CheckIsActive_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EB34 RID: 60212 RVA: 0x0007EA29 File Offset: 0x0007CC29
		public IOptionsCategory(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040098A6 RID: 39078
		private static readonly IntPtr NativeMethodInfoPtr_get_Title_Public_Abstract_Virtual_New_get_LocalizedString_0;

		// Token: 0x040098A7 RID: 39079
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Abstract_Virtual_New_get_Sprite_0;

		// Token: 0x040098A8 RID: 39080
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsActive_Public_Abstract_Virtual_New_Boolean_0;
	}
}
