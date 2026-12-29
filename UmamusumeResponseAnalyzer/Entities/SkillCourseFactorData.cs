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
            CourseFactorMeta meta,
            List<JArray> courses,
            List<JArray> skills,
            Dictionary<string, CourseTierTable> per,
            Dictionary<string, string>? factors = null,
            List<int>? inhIds = null,
            Dictionary<string, string>? seasons = null)
        {
            if (meta is not { Kind: "skill_course_factor", Schema: 1 } || string.IsNullOrWhiteSpace(meta.SourceVersion))
                throw new JsonSerializationException($"meta: kind={meta?.Kind}, schema={meta?.Schema}, sourceVersion={meta?.SourceVersion}");
            if (courses is not { Count: > 0 } || skills is not { Count: > 0 } || per is not { Count: > 0 })
                throw new JsonSerializationException($"courses={courses?.Count}, skills={skills?.Count}, per={per?.Count}");

            Meta = meta;
            Courses = courses;
            Skills = skills;
            Per = per;
            Factors = factors ?? [];
            InhIds = inhIds ?? [];
            Seasons = seasons ?? [];

            SkillIndex = [];
            for (var i = 0; i < Skills.Count; i++)
            {
                if (Skills[i] is not { Count: > 0 } row || row[0].Value<int?>() is not int id || !SkillIndex.TryAdd(id, i))
                    throw new JsonSerializationException($"skills[{i}][0]");
            }
            foreach (var (courseId, table) in Per)
                if (table?.T?.Length != Skills.Count * 4)
                    throw new JsonSerializationException($"per.{courseId}.t.Length={table?.T?.Length}, skills.Count={Skills.Count}");
            for (var i = 0; i < Courses.Count; i++)
                if (Courses[i] is not { Count: >= 2 } row || row[0].Value<string>() is not string id || !Per.ContainsKey(id))
                    throw new JsonSerializationException($"courses[{i}]");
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

        /// <summary>取技能档位（S/A/B/C/-）。跑法按站点编号（0 逃、1 先、2 差、3 追），越界或无记录返回 null。</summary>
        public char? GetTier(string courseId, int style, int skillId)
        {
            if (style is < 0 or > 3 || !Per.TryGetValue(courseId, out var table) || !SkillIndex.TryGetValue(skillId, out var index))
                return null;
            return table.T[index * 4 + style];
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
