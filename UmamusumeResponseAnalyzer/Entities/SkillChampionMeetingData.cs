using Newtonsoft.Json;

namespace UmamusumeResponseAnalyzer.Entities
{
    /// <summary>
    /// skill_champion_meeting.br：各赛道各跑法的技能马身收益与站点评分，覆盖当期大赛与往期大赛，不含竞技场。
    /// </summary>
    public sealed class SkillChampionMeetingData
    {
        [JsonConstructor]
        public SkillChampionMeetingData(
            ChampionMeetingMeta? meta = null,
            Dictionary<string, Dictionary<int, Dictionary<int, double>>>? body = null,
            Dictionary<string, Dictionary<int, Dictionary<int, double>>>? score = null,
            Dictionary<string, Dictionary<int, Dictionary<int, double[]>>>? range = null)
        {
            Meta = meta ?? new ChampionMeetingMeta();
            Body = body ?? [];
            Score = score ?? [];
            Range = range ?? [];
        }

        public ChampionMeetingMeta Meta { get; }

        /// <summary>courseId → style(0逃1先2差3追) → skillId → 期望马身</summary>
        public Dictionary<string, Dictionary<int, Dictionary<int, double>>> Body { get; }

        /// <summary>courseId → style → skillId → 站点评分</summary>
        public Dictionary<string, Dictionary<int, Dictionary<int, double>>> Score { get; }

        /// <summary>courseId → style → skillId → [下限, 上限]</summary>
        public Dictionary<string, Dictionary<int, Dictionary<int, double[]>>> Range { get; }

        /// <summary>取期望马身；赛道或技能不在表里返回 null</summary>
        public double? GetBody(string courseId, int style, int skillId)
            => Body.TryGetValue(courseId, out var byStyle)
               && byStyle.TryGetValue(style, out var bySkill)
               && bySkill.TryGetValue(skillId, out var value) ? value : null;

        /// <summary>取站点评分</summary>
        public double? GetScore(string courseId, int style, int skillId)
            => Score.TryGetValue(courseId, out var byStyle)
               && byStyle.TryGetValue(style, out var bySkill)
               && bySkill.TryGetValue(skillId, out var value) ? value : null;

        /// <summary>取马身浮动区间，没有浮动数据返回 null</summary>
        public (double Low, double High)? GetRange(string courseId, int style, int skillId)
            => Range.TryGetValue(courseId, out var byStyle)
               && byStyle.TryGetValue(style, out var bySkill)
               && bySkill.TryGetValue(skillId, out var value)
               && value.Length >= 2 ? (value[0], value[1]) : null;
    }

    public sealed class ChampionMeetingMeta
    {
        public int Schema { get; set; }
        public string Kind { get; set; } = string.Empty;
        public string SourceVersion { get; set; } = string.Empty;
        public string EngineHash { get; set; } = string.Empty;
        public string BuiltAt { get; set; } = string.Empty;
        public Dictionary<string, string> FetchedAt { get; set; } = [];
        public List<string> SourceUrls { get; set; } = [];
        public List<string> Courses { get; set; } = [];
        public List<string> Missing { get; set; } = [];
        public List<string> Styles { get; set; } = [];
        public int SkillCount { get; set; }
        public ChampionMeetingTiers Tiers { get; set; } = new();
        public string Encoding { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }

    public sealed class ChampionMeetingTiers
    {
        public List<string> Upcoming { get; set; } = [];
        public List<string> G1 { get; set; } = [];
    }
}
