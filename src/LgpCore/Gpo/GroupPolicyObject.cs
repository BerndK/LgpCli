using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace LgpCore.Gpo
{
  //see GPEdit.h https://github.com/tpn/winsdk-10/blob/master/Include/10.0.10240.0/um/GPEdit.h
  //see doc https://learn.microsoft.com/de-de/windows/win32/api/gpedit/nn-gpedit-igrouppolicyobject
  //registry based items are stored in HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Group Policy Objects\{XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX}Machine\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\LAPS
  //but are then reflected in the 'normal' registry like: HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\LAPS
  //restart GPEdit to see the changes in policies
  //the values shown in the GPEdit.msc are defined e.g. in "C:\Windows\PolicyDefinitions\LAPS.admx"
  //this is not for Audit or security based stuff located below "Windows Settings"! They are probably directly registry based or in files like the audit.csv (see AdvancedAuditPolicyWrapper.cs).
  //the registry based settings are typically located below GPEdit.msc "administrative templates"

  public static class GroupPolicyObjectGuids
  {
    public const string InterfaceGuid = "EA502723-A23D-11d1-A7D3-0000F87571E3";
    public const string ClassGuid =     "EA502722-A23D-11d1-A7D3-0000F87571E3";
  }

  /// <summary>
  /// Represents a Group Policy Object (IGroupPolicyObject from GPEdit.h).
  /// </summary>
  /// <remarks>
  /// Source generated COM interop (ComWrappers), works with and without Native AOT (.NET 8+).
  /// Create the instance with <see cref="Infrastructure.ComWrappersHelper"/> (see <see cref="GpoHelper.InitGpo"/>).
  /// All methods return HRESULT natively; the generated code throws an exception on failure,
  /// so the methods are declared as void (do not add a return value without [PreserveSig], this would add a hidden out parameter).
  /// </remarks>
  //see https://learn.microsoft.com/en-us/dotnet/standard/native-interop/comwrappers-source-generation
  [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
  [Guid(GroupPolicyObjectGuids.InterfaceGuid)]
  public partial interface IGroupPolicyObject
  {
    /// <summary>
    /// Creates a new GPO in the Active Directory with the specified display name and opens it.
    /// </summary>
    /// <param name="domainName">The Active Directory path of the domain.</param>
    /// <param name="displayName">The display name of the new GPO.</param>
    /// <param name="flags">The flags to use when opening the GPO.</param>
    void New(string domainName, string displayName, GpoOpen flags);

    /// <summary>
    /// Opens the specified Group Policy Object in the Active Directory.
    /// </summary>
    /// <param name="path">The Active Directory path of the GPO.</param>
    /// <param name="flags">The flags to use when opening the GPO.</param>
    void OpenDSGPO(string path, GpoOpen flags);

    /// <summary>
    /// Opens the local machine Group Policy Object.
    /// </summary>
    /// <param name="flags">The flags to use when opening the GPO.</param>
    void OpenLocalMachineGPO(GpoOpen flags);

    /// <summary>
    /// Opens the Group Policy Object on a remote machine.
    /// </summary>
    /// <param name="computerName">The name of the remote computer.</param>
    /// <param name="flags">The flags to use when opening the GPO.</param>
    void OpenRemoteMachineGPO(string computerName, GpoOpen flags);

    /// <summary>
    /// Saves the registry policy settings to disk and updates the revision number of the GPO.
    /// For the local GPO this triggers a policy refresh.
    /// </summary>
    /// <param name="machine">If true, the machine settings are saved, otherwise the user settings.</param>
    /// <param name="add">True for add operations; false if the last policy setting for the extension is removed.</param>
    /// <param name="extension">The GUID of the client side extension (REGISTRY_EXTENSION_GUID for registry.pol).</param>
    /// <param name="app">The GUID of the snap-in used to edit the policy.</param>
    void Save(
      [MarshalAs(UnmanagedType.Bool)] bool machine,
      [MarshalAs(UnmanagedType.Bool)] bool add,
      in Guid extension,
      in Guid app);

    /// <summary>
    /// Deletes the Group Policy Object.
    /// </summary>
    void Delete();

    /// <summary>
    /// Gets the unique name of the Group Policy Object (a GUID for DS GPOs, the computer name for local GPOs).
    /// </summary>
    /// <param name="name">Buffer that receives the name.</param>
    /// <param name="maxLength">The size of the buffer in characters.</param>
    void GetName(
      [MarshalUsing(CountElementName = nameof(maxLength))] [Out] char[] name,
      int maxLength);

    /// <summary>
    /// Gets the display name of the Group Policy Object.
    /// </summary>
    /// <param name="name">Buffer that receives the display name.</param>
    /// <param name="maxLength">The size of the buffer in characters.</param>
    void GetDisplayName(
      [MarshalUsing(CountElementName = nameof(maxLength))] [Out] char[] name,
      int maxLength);

    /// <summary>
    /// Sets the display name of the Group Policy Object.
    /// </summary>
    /// <param name="name">The new display name.</param>
    void SetDisplayName(string name);

    /// <summary>
    /// Gets the path to the Group Policy Object.
    /// </summary>
    /// <param name="path">Buffer that receives the path.</param>
    /// <param name="maxPath">The size of the buffer in characters.</param>
    void GetPath(
      [MarshalUsing(CountElementName = nameof(maxPath))] [Out] char[] path,
      int maxPath);

    /// <summary>
    /// Gets the Active Directory path to the root of the specified section.
    /// </summary>
    /// <param name="section">The section of the GPO.</param>
    /// <param name="path">Buffer that receives the path.</param>
    /// <param name="maxPath">The size of the buffer in characters.</param>
    void GetDSPath(
      GpoSection section,
      [MarshalUsing(CountElementName = nameof(maxPath))] [Out] char[] path,
      int maxPath);

    /// <summary>
    /// Gets the file system path to the root of the specified section.
    /// </summary>
    /// <param name="section">The section of the GPO.</param>
    /// <param name="path">Buffer that receives the path.</param>
    /// <param name="maxPath">The size of the buffer in characters.</param>
    void GetFileSysPath(
      GpoSection section,
      [MarshalUsing(CountElementName = nameof(maxPath))] [Out] char[] path,
      int maxPath);

    /// <summary>
    /// Gets a handle to the root of the registry key for the specified section (owned by the caller).
    /// </summary>
    /// <param name="section">The section of the GPO (User or Machine).</param>
    /// <param name="key">Receives the HKEY.</param>
    void GetRegistryKey(GpoSection section, out nint key);

    /// <summary>
    /// Gets the options for the Group Policy Object.
    /// </summary>
    /// <param name="options">Receives the options.</param>
    void GetOptions(out GpoOption options);

    /// <summary>
    /// Sets the options for the Group Policy Object.
    /// </summary>
    /// <param name="options">The options to set.</param>
    /// <param name="mask">The options to change.</param>
    void SetOptions(GpoOption options, uint mask);

    /// <summary>
    /// Gets the type of the Group Policy Object.
    /// </summary>
    /// <param name="gpoType">Receives the type.</param>
    void GetType(out GpoType gpoType);

    /// <summary>
    /// Gets the machine name of the remote GPO (the name passed to OpenRemoteMachineGPO).
    /// </summary>
    /// <param name="name">Buffer that receives the machine name.</param>
    /// <param name="maxLength">The size of the buffer in characters.</param>
    void GetMachineName(
      [MarshalUsing(CountElementName = nameof(maxLength))] [Out] char[] name,
      int maxLength);

    /// <summary>
    /// Gets the property sheet pages associated with the Group Policy Object.
    /// </summary>
    /// <param name="pages">Receives a pointer to an array of HPROPSHEETPAGE handles.</param>
    /// <param name="pageCount">Receives the number of pages.</param>
    void GetPropertySheetPages(out nint pages, out uint pageCount);
  }
}