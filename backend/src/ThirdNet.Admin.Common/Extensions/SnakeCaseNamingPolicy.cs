using System.Linq;
using System.Text.Json;

namespace ThirdNet.Admin.Common.Extensions
{
    /// <summary>
    /// snake_case JSON 命名策略
    /// </summary>
    public class SnakeCaseNamingPolicy : JsonNamingPolicy
    {
        public static readonly SnakeCaseNamingPolicy Instance = new();

        public override string ConvertName(string name)
        {
            return string.Concat(
                name.Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLower(c) : char.ToLower(c).ToString())
            );
        }
    }
}
