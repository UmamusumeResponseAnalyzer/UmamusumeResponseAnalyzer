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
            ChampionMeetingMeta meta,
            Dictionary<string, Dictionary<int, Dictionary<int, double>>> body,
            Dictionary<string, Dictionary<int, Dictionary<int, double>>> score,
            Dictionary<string, Dictionary<int, Dictionary<int, double[]>>> range)
        {
            if (meta is not { Kind: "skill_champion_meeting", Schema: 1 } || string.IsNullOrWhiteSpace(meta.SourceVersion))
                throw new JsonSerializationException($"meta: kind={meta?.Kind}, schema={meta?.Schema}, sourceVersion={meta?.SourceVersion}");
            if (meta.BodySource is not ("precomputed" or "simulator"))
                throw new JsonSerializationException($"meta.bodySource={meta.BodySource}");
            if (body is not { Count: > 0 } || score?.Count != body.Count || range?.Count != body.Count)
                throw new JsonSerializationException($"body={body?.Count}, score={score?.Count}, range={range?.Count}");

            foreach (var (courseId, lengths) in body)
            {
                if (lengths is not { Count: 4 }
                    || !score.TryGetValue(courseId, out var scores) || scores is not { Count: 4 }
                    || !range.TryGetValue(courseId, out var ranges) || ranges is not { Count: 4 })
                    throw new JsonSerializationException($"body/score/range: {courseId}");

                for (var style = 0; style < 4; style++)
                {
                    if (lengths.GetValueOrDefault(style) is not { Count: > 0 }
                        || scores.GetValueOrDefault(style) is null
                        || ranges.GetValueOrDefault(style) is not { } intervals)
                        throw new JsonSerializationException($"body/score/range: {courseId}[{style}]");
                    foreach (var (skillId, interval) in intervals)
                        if (interval is not [var low, var high] || !double.IsFinite(low) || !double.IsFinite(high) || low > high)
                            throw new JsonSerializationException($"range.{courseId}[{style}][{skillId}]");
                }
            }
            Meta = meta;
            Body = body;
            Score = score;
            Range = range;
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
               && bySkill.TryGetValue(skillId, out var value) ? (value[0], value[1]) : null;
    }

    public sealed class ChampionMeetingMeta
    {
        public int Schema { get; set; }
        public string Kind { get; set; } = string.Empty;
        public string SourceVersion { get; set; } = string.Empty;
        /// <summary>马身与浮动数据来源，precomputed 为站点预计算，simulator 为模拟器计算。</summary>
        public string BodySource { get; set; } = string.Empty;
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
