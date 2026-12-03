using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BEE RID: 3054
	public class DroneStationActivator : MonoBehaviour
	{
		// Token: 0x0600F91D RID: 63773 RVA: 0x004026B4 File Offset: 0x004008B4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStationActivator()
		{
			Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneStationActivator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr);
			DroneStationActivator.NativeFieldInfoPtr_OnActivated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr, "OnActivated");
			DroneStationActivator.NativeMethodInfoPtr_add_OnActivated_Public_add_Void_ActivatedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr, 100693911);
			DroneStationActivator.NativeMethodInfoPtr_remove_OnActivated_Public_rem_Void_ActivatedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr, 100693912);
			DroneStationActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr, 100693913);
			DroneStationActivator.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr, 100693914);
			DroneStationActivator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr, 100693915);
		}

		// Token: 0x0600F91E RID: 63774 RVA: 0x0040275C File Offset: 0x0040095C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317594, XrefRangeEnd = 317598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnActivated(DroneStationActivator.ActivatedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.NativeMethodInfoPtr_add_OnActivated_Public_add_Void_ActivatedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F91F RID: 63775 RVA: 0x004027A0 File Offset: 0x004009A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317598, XrefRangeEnd = 317602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnActivated(DroneStationActivator.ActivatedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.NativeMethodInfoPtr_remove_OnActivated_Public_rem_Void_ActivatedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F920 RID: 63776 RVA: 0x004027E4 File Offset: 0x004009E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 259902, RefRangeEnd = 259904, XrefRangeStart = 259902, XrefRangeEnd = 259904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F921 RID: 63777 RVA: 0x00402818 File Offset: 0x00400A18
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject GetCustomGuiPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x0600F922 RID: 63778 RVA: 0x00402858 File Offset: 0x00400A58
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStationActivator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F923 RID: 63779 RVA: 0x00085C6B File Offset: 0x00083E6B
		public DroneStationActivator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700503A RID: 20538
		// (get) Token: 0x0600F924 RID: 63780 RVA: 0x00402894 File Offset: 0x00400A94
		// (set) Token: 0x0600F925 RID: 63781 RVA: 0x00085C74 File Offset: 0x00083E74
		public unsafe DroneStationActivator.ActivatedDelegate OnActivated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationActivator.NativeFieldInfoPtr_OnActivated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationActivator.ActivatedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationActivator.NativeFieldInfoPtr_OnActivated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A1B4 RID: 41396
		private static readonly IntPtr NativeFieldInfoPtr_OnActivated;

		// Token: 0x0400A1B5 RID: 41397
		private static readonly IntPtr NativeMethodInfoPtr_add_OnActivated_Public_add_Void_ActivatedDelegate_0;

		// Token: 0x0400A1B6 RID: 41398
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnActivated_Public_rem_Void_ActivatedDelegate_0;

		// Token: 0x0400A1B7 RID: 41399
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A1B8 RID: 41400
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0;

		// Token: 0x0400A1B9 RID: 41401
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001785 RID: 6021
		public sealed class ActivatedDelegate : MulticastDelegate
		{
			// Token: 0x0601932D RID: 103213 RVA: 0x005E2DC0 File Offset: 0x005E0FC0
			// Note: this type is marked as 'beforefieldinit'.
			static ActivatedDelegate()
			{
				Il2CppClassPointerStore<DroneStationActivator.ActivatedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneStationActivator>.NativeClassPtr, "ActivatedDelegate");
				DroneStationActivator.ActivatedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator.ActivatedDelegate>.NativeClassPtr, 100693916);
				DroneStationActivator.ActivatedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator.ActivatedDelegate>.NativeClassPtr, 100693917);
				DroneStationActivator.ActivatedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator.ActivatedDelegate>.NativeClassPtr, 100693918);
				DroneStationActivator.ActivatedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationActivator.ActivatedDelegate>.NativeClassPtr, 100693919);
			}

			// Token: 0x0601932E RID: 103214 RVA: 0x005E2E34 File Offset: 0x005E1034
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActivatedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationActivator.ActivatedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.ActivatedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601932F RID: 103215 RVA: 0x005E2E90 File Offset: 0x005E1090
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.ActivatedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019330 RID: 103216 RVA: 0x005E2EC4 File Offset: 0x005E10C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.ActivatedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019331 RID: 103217 RVA: 0x005E2F28 File Offset: 0x005E1128
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationActivator.ActivatedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019332 RID: 103218 RVA: 0x000D2BB4 File Offset: 0x000D0DB4
			public ActivatedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019333 RID: 103219 RVA: 0x000D2BBD File Offset: 0x000D0DBD
			public static implicit operator DroneStationActivator.ActivatedDelegate(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<DroneStationActivator.ActivatedDelegate>(A_0);
			}

			// Token: 0x06019334 RID: 103220 RVA: 0x000D2BC5 File Offset: 0x000D0DC5
			public static DroneStationActivator.ActivatedDelegate operator +(DroneStationActivator.ActivatedDelegate A_0, DroneStationActivator.ActivatedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DroneStationActivator.ActivatedDelegate>();
			}

			// Token: 0x06019335 RID: 103221 RVA: 0x000D2BD3 File Offset: 0x000D0DD3
			public static DroneStationActivator.ActivatedDelegate operator -(DroneStationActivator.ActivatedDelegate A_0, DroneStationActivator.ActivatedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<DroneStationActivator.ActivatedDelegate>();
				}
				return result;
			}

			// Token: 0x0401047C RID: 66684
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0401047D RID: 66685
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x0401047E RID: 66686
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x0401047F RID: 66687
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
