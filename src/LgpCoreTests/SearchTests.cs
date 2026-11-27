using FluentAssertions;
using Infrastructure;
using LgpCore.AdmParser;
using LgpCore.Gpo;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace LgpCoreTests
{
  public class SearchTests
  {
    [Test]
    public async Task SearchTest()
    {
      var admFolder = AdmFolder.SystemDefault();
      await admFolder.ParseAsync();


      string StringSelector(Policy policy)
      {
        return policy.DisplayNameResolved() + policy.ExplainTextResolved();
      }

      var sw = Stopwatch.StartNew();
      var found = admFolder.AllPolicies.Values.SearchItemsOldStyle("Security|Internet Explorer", StringSelector, "|", StringComparison.OrdinalIgnoreCase).ToList();

      Console.WriteLine($"{found.Count} items found {sw.ElapsedMilliseconds}ms");

      sw.Restart();
      found = admFolder.AllPolicies.Values.SearchItems("Security|Internet Explorer", StringSelector, "|", StringComparison.OrdinalIgnoreCase).ToList();
      Console.WriteLine($"{found.Count} items found {sw.ElapsedMilliseconds}ms");

    }

    [Test]
    public void EscapeTest()
    {
      var text = "Space Quote\"Tab:\t,Return\rNewLine\n.";
      Console.WriteLine(text);
      var escaped = Regex.Escape(text);
      Console.WriteLine(escaped);
      var unescaped = Regex.Unescape(escaped);
      Console.WriteLine(unescaped);
    }

    [Test]
    public void SearchValuesTest()
    {
      var tokenSeparator = "|";
      var comparisonType = StringComparison.OrdinalIgnoreCase;
      var searchText = "Root\\Windows Components\\Account Notifications";

      ReadOnlySpan<string> searchTokens = tokenSeparator != null
        ? new ReadOnlySpan<string>(searchText.Split(tokenSeparator, StringSplitOptions.RemoveEmptyEntries))
        : new ReadOnlySpan<string>(new string[] { searchText });

      var searchValues = SearchValues.Create(searchTokens, comparisonType);

      var index = searchText.AsSpan().IndexOfAny(searchValues);
      Console.WriteLine($"{index}");
      index.Should().Be(0);

      //test SearchItems with the same search values
      var list = new List<string>
      {
        "Root\\Windows Components\\Account Notifications",
      };

      var found = list.SearchItems(searchText, s => s, tokenSeparator, comparisonType).ToList();
      found.Count.Should().Be(1);
    }
  }
}
