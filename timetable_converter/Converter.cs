using System.Text.Json;
using System.Text.RegularExpressions;

namespace timetable_converter;

public abstract partial class Converter
{
    public static void Run()
    {
        var file = File.ReadAllText("class_data.json");
        var courseList = JsonSerializer.Deserialize<List<CourseInfo>>(file)!;

        var resultTexts = (from @group in courseList.GroupBy(c => new
            {
                c.kcmc,
                c.tmc,
                c.croommc,
                c.zcstr,
                c.xingqi
            })
            let firstItem = @group.First()
            select new List<object>
            {
                RegexJs().Match(firstItem.kcmc).Value,
                RegexJs().Match(firstItem.tmc).Value,
                RegexNoVerbose().Replace(RegexJs().Match(firstItem.croommc).Value, "").ToUpper(),
                firstItem.zcstr.Split(',').Select(int.Parse).ToArray(),
                firstItem.xingqi,
                @group.Select(c => c.djc).ToArray()
            }
            into finalArray
            select Regex.Unescape(JsonSerializer.Serialize(finalArray))).ToList();
        
        foreach (var resultText in resultTexts)
        {
            Console.WriteLine($"{resultText},");
        }

        Console.ReadKey();
    }

    [GeneratedRegex(@"(?<=>)[^<]+")]
    private static partial Regex RegexJs();
    // <a href=\"javascript:void(0);\" onclick=\"openKckb('31bdca7d65ae448885d24c93e4185321')\">计算方法</a>
    // 筛选在 ">" 和 "<" 中间的内容
    
    [GeneratedRegex("区[a-z]")]
    private static partial Regex RegexNoVerbose();
    
    class CourseInfo
    {
        public string kcmc { get; set; }
        public string zcstr { get; set; }
        public string croommc { get; set; }
        public string tmc { get; set; }
        public int xingqi { get; set; }
        public int djc { get; set; }
    }
}
