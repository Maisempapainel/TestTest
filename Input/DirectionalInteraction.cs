using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B8F RID: 2959
	public class DirectionalInteraction : Object
	{
		// Token: 0x0600F23A RID: 62010 RVA: 0x003EB984 File Offset: 0x003E9B84
		// Note: this type is marked as 'beforefieldinit'.
		static DirectionalInteraction()
		{
			Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "DirectionalInteraction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr);
			DirectionalInteraction.NativeFieldInfoPtr_Direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr, "Direction");
			DirectionalInteraction.NativeFieldInfoPtr_PressPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr, "PressPoint");
			DirectionalInteraction.NativeFieldInfoPtr_TOLERANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr, "TOLERANCE");
			DirectionalInteraction.NativeMethodInfoPtr_Initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr, 100693068);
			DirectionalInteraction.NativeMethodInfoPtr_Process_Public_Virtual_Final_New_Void_byref_InputInteractionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr, 100693069);
			DirectionalInteraction.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr, 100693070);
			DirectionalInteraction.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr, 100693071);
		}

		// Token: 0x0600F23B RID: 62011 RVA: 0x003EBA40 File Offset: 0x003E9C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310264, XrefRangeEnd = 310270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectionalInteraction.NativeMethodInfoPtr_Initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F23C RID: 62012 RVA: 0x003EBA68 File Offset: 0x003E9C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310270, XrefRangeEnd = 310285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Process(ref InputInteractionContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectionalInteraction.NativeMethodInfoPtr_Process_Public_Virtual_Final_New_Void_byref_InputInteractionContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F23D RID: 62013 RVA: 0x003EBAB0 File Offset: 0x003E9CB0
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectionalInteraction.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F23E RID: 62014 RVA: 0x003EBAE4 File Offset: 0x003E9CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310285, XrefRangeEnd = 310286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectionalInteraction() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DirectionalInteraction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectionalInteraction.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F23F RID: 62015 RVA: 0x00082467 File Offset: 0x00080667
		public DirectionalInteraction(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E12 RID: 19986
		// (get) Token: 0x0600F240 RID: 62016 RVA: 0x003EBB20 File Offset: 0x003E9D20
		// (set) Token: 0x0600F241 RID: 62017 RVA: 0x00082470 File Offset: 0x00080670
		public unsafe float Direction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DirectionalInteraction.NativeFieldInfoPtr_Direction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DirectionalInteraction.NativeFieldInfoPtr_Direction)) = value;
			}
		}

		// Token: 0x17004E13 RID: 19987
		// (get) Token: 0x0600F242 RID: 62018 RVA: 0x003EBB48 File Offset: 0x003E9D48
		// (set) Token: 0x0600F243 RID: 62019 RVA: 0x0008248B File Offset: 0x0008068B
		public unsafe float PressPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DirectionalInteraction.NativeFieldInfoPtr_PressPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DirectionalInteraction.NativeFieldInfoPtr_PressPoint)) = value;
			}
		}

		// Token: 0x17004E14 RID: 19988
		// (get) Token: 0x0600F244 RID: 62020 RVA: 0x003EBB70 File Offset: 0x003E9D70
		// (set) Token: 0x0600F245 RID: 62021 RVA: 0x000824A6 File Offset: 0x000806A6
		public unsafe static float TOLERANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(DirectionalInteraction.NativeFieldInfoPtr_TOLERANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DirectionalInteraction.NativeFieldInfoPtr_TOLERANCE, (void*)(&value));
			}
		}

		// Token: 0x04009D2B RID: 40235
		private static readonly IntPtr NativeFieldInfoPtr_Direction;

		// Token: 0x04009D2C RID: 40236
		private static readonly IntPtr NativeFieldInfoPtr_PressPoint;

		// Token: 0x04009D2D RID: 40237
		private static readonly IntPtr NativeFieldInfoPtr_TOLERANCE;

		// Token: 0x04009D2E RID: 40238
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Static_Void_0;

		// Token: 0x04009D2F RID: 40239
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Final_New_Void_byref_InputInteractionContext_0;

		// Token: 0x04009D30 RID: 40240
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

		// Token: 0x04009D31 RID: 40241
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
