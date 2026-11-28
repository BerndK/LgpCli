using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Infrastructure
{
	/// <summary>
	/// This is to create a COM object and get an interface instance from it.
	/// This is useful in the context of source generated Com-Interop code ([GeneratedComInterface]), with and without Native AOT.
	/// </summary>
	/// <remarks>
	/// Lifetime: the returned <see cref="IDisposable"/> releases the native COM object immediately (ComObject.FinalRelease).
	/// Dispose it on the thread that created the object (e.g. the STA thread for apartment threaded objects),
	/// after everything obtained from the object (e.g. registry handles) is closed. Do not use the instance after disposing.
	/// Without disposing, the object is released later by the GC finalizer thread.
	/// </remarks>
	/// <example>
	///   [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
	///   [Guid(GroupPolicyObjectGuids.InterfaceGuid)]
	///   public partial interface IGroupPolicyObject
	///   {
	///     void New(string domainName, string displayName, GpoOpen flags);
	///     ...
	///   }
	///
	///   using (ComWrappersHelper.GetComInterfaceInstance&lt;IGroupPolicyObject&gt;(out var gpo, GroupPolicyObjectGuids.ClassGuid, GroupPolicyObjectGuids.InterfaceGuid))
	///   {
	///     gpo.OpenLocalMachineGPO(GpoOpen.LoadRegistry);
	///   }
	/// </example>
	public static unsafe partial class ComWrappersHelper
	{
		private static readonly StrategyBasedComWrappers comWrappers = new StrategyBasedComWrappers();

		public static IDisposable GetComInterfaceInstance<T>(out T instance, string classGuid, string interfaceGuid)
		{
			return GetComInterfaceInstance(out instance, new Guid(classGuid), new Guid(interfaceGuid));
		}

		public static IDisposable GetComInterfaceInstance<T>(out T instance, Guid classGuid, Guid interfaceGuid)
		{
			if (!typeof(T).IsInterface)
				throw new InvalidOperationException("Type must be an interface");

			var res = CoCreateInstance(
				&classGuid,
				null,
				/* CLSCTX_INPROC_SERVER */ 1,
				&interfaceGuid,
				out nint objPtr);
			if (res != 0 || objPtr == 0)
				throw new InvalidOperationException($"Failed to create COM object. Error code: 0x{res:X8}");

			object wrapper;
			try
			{
				//UniqueInstance: no cache lookup by native pointer, so a stale wrapper of an already released object (same address) can't be returned
				wrapper = comWrappers.GetOrCreateObjectForComInstance(objPtr, CreateObjectFlags.UniqueInstance);
			}
			finally
			{
				//the wrapper holds its own reference
				Marshal.Release(objPtr);
			}

			instance = (T)wrapper;
			var comObject = (ComObject)wrapper;
			return Disposable.Create(() => comObject.FinalRelease());
		}

		[LibraryImport("ole32")]
		private static partial int CoCreateInstance(Guid* rclsid, void* pUnkOuter, uint dwClsContext, Guid* riid, out nint ppv);

	}
}