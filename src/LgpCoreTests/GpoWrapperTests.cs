using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using LgpCore.Gpo;

namespace LgpCoreTests
{
  public class GpoWrapperTests
  {
    [RequiresThread(ApartmentState.STA)]
    [TestCase(GpoSection.Root)]
    [TestCase(GpoSection.Machine)]
    [TestCase(GpoSection.User)]
    public void GpoPathTest(GpoSection section)
    {
	    using (GpoHelper.InitGpo(out var gpo))
      {
        Console.WriteLine($"GpoSection: {section}");
        var buffer = new char[256];

        string BufferToString()
        {
          var length = Array.IndexOf(buffer, '\0');
          return new string(buffer, 0, length < 0 ? buffer.Length : length);
        }

        gpo.GetName(buffer, buffer.Length);
        Console.WriteLine($"Name: {BufferToString()}");
        
        gpo.GetDisplayName(buffer, buffer.Length);
        Console.WriteLine($"DisplayName: {BufferToString()}");
        
        gpo.GetFileSysPath(section, buffer, buffer.Length);
        Console.WriteLine($"FileSysPath: {BufferToString()}");

        gpo.GetPath(buffer, buffer.Length);
        Console.WriteLine($"Path: {BufferToString()}");
      }
    }

    [RequiresThread(ApartmentState.STA)]
    [TestCase(GpoSection.Machine)]
    [TestCase(GpoSection.User)]
    public void EnumSettingsStaTest(GpoSection section)
    {
      var settings = GpoHelper.EnumSettings(section);

      //var settings = GpoHelper.RunStaThread(() => GpoHelper.EnumSettings((GpoWrapper.GpoSection)5));

      foreach (var setting in settings)
      {
        Console.WriteLine($"{setting.Path}|{setting.Name} '{setting.Value}' ({setting.ValueKind})");
      }
    }
  }
}
