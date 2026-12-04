using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace UmamusumeResponseAnalyzer.Entities
{
    /// <summary>
    /// skill_course_factor.br：各赛道各跑法的技能档位（S/A/B/C），覆盖当期大赛与竞技场，不含马身。
    /// </summary>
    public sealed class SkillCourseFactorData
    {
        [JsonConstructor]
        public SkillCourseFactorData(
            CourseFactorMeta? meta = null,
            List<JArray>? courses = null,
            List<JArray>? skills = null,
            Dictionary<string, CourseTierTable>? per = null,
            Dictionary<string, string>? factors = null,
            List<int>? inhIds = null,
            Dictionary<string, string>? seasons = null)
        {
            Meta = meta ?? new CourseFactorMeta();
            Courses = courses ?? [];
            Skills = skills ?? [];
            Per = per ?? [];
            Factors = factors ?? [];
            InhIds = inhIds ?? [];
            Seasons = seasons ?? [];

            SkillIndex = [];
            for (var i = 0; i < Skills.Count; i++)
                if (Skills[i].Count > 0)
                    SkillIndex[Skills[i][0].Value<int>()] = i;
        }

        public CourseFactorMeta Meta { get; }
        public List<JArray> Courses { get; }
        public List<JArray> Skills { get; }
        public Dictionary<string, CourseTierTable> Per { get; }
        public Dictionary<string, string> Factors { get; }
        public List<int> InhIds { get; }

        /// <summary>技能 id → 站点赛季原文（「春天」「秋或冬」「春或樱花季」）；无赛季标记的技能不在表里</summary>
        public Dictionary<string, string> Seasons { get; }

        /// <summary>技能 id → skills 数组下标</summary>
        public Dictionary<int, int> SkillIndex { get; }

        /// <summary>取某赛道某跑法下技能的档位字符（S/A/B/C/-），赛道或技能不在表里返回 null</summary>
        public char? GetTier(string courseId, int style, int skillId)
        {
            if (!Per.TryGetValue(courseId, out var table) || !SkillIndex.TryGetValue(skillId, out var index))
                return null;
            var pos = index * 4 + style;
            return pos >= 0 && pos < table.T.Length ? table.T[pos] : null;
        }

        /// <summary>取技能赛季原文（如「春天」「秋或冬」），无赛季标记返回 null</summary>
        public string? GetSeason(int skillId)
            => Seasons.TryGetValue(skillId.ToString(CultureInfo.InvariantCulture), out var season) ? season : null;

        /// <summary>技能在指定赛季是否可用：「秋或冬」这类多值原文按字包含判断；season 为空或无赛季标记的技能恒可用</summary>
        public bool IsAvailableInSeason(int skillId, string? season)
            => string.IsNullOrEmpty(season) || GetSeason(skillId) is not { Length: > 0 } s || s.Contains(season, StringComparison.Ordinal);

        /// <summary>取赛道中文名</summary>
        public string? GetCourseName(string courseId)
            => Courses.FirstOrDefault(x => x.Count > 1 && x[0].Value<string>() == courseId)?[1]?.Value<string>();
    }

    public sealed class CourseFactorMeta
    {
        public int Schema { get; set; }
        public string Kind { get; set; } = string.Empty;
        public string SourceVersion { get; set; } = string.Empty;
        public string BuiltAt { get; set; } = string.Empty;
        public string SourceHash { get; set; } = string.Empty;
        public List<UpcomingCourse> Upcoming { get; set; } = [];
        public CourseFactorTiers Tiers { get; set; } = new();
        public string Note { get; set; } = string.Empty;
    }

    public sealed class CourseFactorTiers
    {
        public List<string> Upcoming { get; set; } = [];
        public List<string> Jjc { get; set; } = [];
    }

    public sealed class UpcomingCourse
    {
        public string CourseId { get; set; } = string.Empty;
        public string Meeting { get; set; } = string.Empty;
        public string RaceDate { get; set; } = string.Empty;
        public string EntryDate { get; set; } = string.Empty;
        public string Kind { get; set; } = string.Empty;
        public long? Ref { get; set; }
    }

    public sealed class CourseTierTable
    {
        public string T { get; set; } = string.Empty;
        public string K { get; set; } = string.Empty;
        public string R { get; set; } = string.Empty;
    }
}
