using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D1B RID: 3355
	public sealed class IsEdibleChangedDelegate : MulticastDelegate
	{
		// Token: 0x060115A0 RID: 71072 RVA: 0x00462670 File Offset: 0x00460870
		// Note: this type is marked as 'beforefieldinit'.
		static IsEdibleChangedDelegate()
		{
			Il2CppClassPointerStore<IsEdibleChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "IsEdibleChangedDelegate");
			IsEdibleChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsEdibleChangedDelegate>.NativeClassPtr, 100697387);
			IsEdibleChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IEdibleModel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsEdibleChangedDelegate>.NativeClassPtr, 100697388);
			IsEdibleChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IEdibleModel_Boolean_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsEdibleChangedDelegate>.NativeClassPtr, 100697389);
			IsEdibleChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsEdibleChangedDelegate>.NativeClassPtr, 100697390);
		}

		// Token: 0x060115A1 RID: 71073 RVA: 0x004626E8 File Offset: 0x004608E8
		[CallerCount(67)]
		[CachedScanResults(RefRangeStart = 35477, RefRangeEnd = 35544, XrefRangeStart = 35477, XrefRangeEnd = 35544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IsEdibleChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IsEdibleChangedDelegate>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsEdibleChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115A2 RID: 71074 RVA: 0x00462744 File Offset: 0x00460944
		[CallerCount(0)]
		public unsafe void Invoke(IEdibleModel model, bool isEdible)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isEdible;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsEdibleChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IEdibleModel_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115A3 RID: 71075 RVA: 0x00462794 File Offset: 0x00460994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(IEdibleModel model, bool isEdible, AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isEdible;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsEdibleChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IEdibleModel_Boolean_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060115A4 RID: 71076 RVA: 0x00462818 File Offset: 0x00460A18
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsEdibleChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115A5 RID: 71077 RVA: 0x00094CEA File Offset: 0x00092EEA
		public IsEdibleChangedDelegate(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x060115A6 RID: 71078 RVA: 0x00094CF3 File Offset: 0x00092EF3
		public static implicit operator IsEdibleChangedDelegate(Action<IEdibleModel, bool> A_0)
		{
			return DelegateSupport.ConvertDelegate<IsEdibleChangedDelegate>(A_0);
		}

		// Token: 0x060115A7 RID: 71079 RVA: 0x00094CFB File Offset: 0x00092EFB
		public static IsEdibleChangedDelegate operator +(IsEdibleChangedDelegate A_0, IsEdibleChangedDelegate A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<IsEdibleChangedDelegate>();
		}

		// Token: 0x060115A8 RID: 71080 RVA: 0x00094D09 File Offset: 0x00092F09
		public static IsEdibleChangedDelegate operator -(IsEdibleChangedDelegate A_0, IsEdibleChangedDelegate A_1)
		{
			Delegate result;
			Delegate @delegate = result = Delegate.Remove(A_0, A_1);
			if (@delegate != null)
			{
				result = @delegate.Cast<IsEdibleChangedDelegate>();
			}
			return result;
		}

		// Token: 0x0400B44A RID: 46154
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400B44B RID: 46155
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IEdibleModel_Boolean_0;

		// Token: 0x0400B44C RID: 46156
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IEdibleModel_Boolean_AsyncCallback_Object_0;

		// Token: 0x0400B44D RID: 46157
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}
}
