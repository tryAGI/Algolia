
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Algolia.Recommend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RecommendSourceGenerationContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.ErrorBase? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.OptionalFilters? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.OptionalFilters>? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.NumericFilters? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.NumericFilters>? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TagFilters? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.TagFilters>? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.AroundRadiusAll? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.AroundRadius? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.AroundPrecisionFromValueItem>? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.AroundPrecisionFromValueItem? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.AroundPrecision? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.InsideBoundingBox? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.SupportedLanguage? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.SupportedLanguage>? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BaseRecommendSearchParams? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.SearchParamsQuery? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.UserData? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BaseIndexSettings? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, string>>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TypoToleranceEnum? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TypoTolerance? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BooleanString? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.IgnorePlurals? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RemoveStopWords? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.QueryType? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RemoveWordsIfNoResults? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.OptionalWords? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.ExactOnSingleWordQuery? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.AlternativesAsExact? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.AlternativesAsExact>? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.AdvancedSyntaxFeatures? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.AdvancedSyntaxFeatures>? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.Distinct? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.IndexSettingsFacets? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.SortRemainingBy? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.Value? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.Recommend.Value>? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.FacetOrdering? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RedirectURL? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BannerImageUrl? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BannerImage? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.BannerImageUrl>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BannerLink? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.Banner? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.Banner>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.ResultCard? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.Widgets? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RenderingContent? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.ReRankingApplyFilter? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.ReRankingApplyFilter>? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BaseRecommendIndexSettings? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendIndexSettings? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendSearchParams? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendSearchParamsVariant4? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BaseRecommendRequest? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.FbtModel? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.FacetFilters? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.FacetFilters>? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.FallbackParams? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.FallbackParamsVariant4? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.FrequentlyBoughtTogether? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BoughtTogetherQuery? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RelatedModel? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RelatedProducts? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RelatedQuery? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TrendingItemsModel? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TrendingItems? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TrendingItemsQuery? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TrendingFacetsModel? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TrendingFacets? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TrendingFacetsQuery? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.LookingSimilarModel? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.LookingSimilar? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.LookingSimilarQuery? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendedForYouModel? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendedForYouQueryParameters? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendedForYouQuery? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendationsRequest? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RedirectRuleIndexMetadata? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RedirectRuleIndexMetadataData? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BaseSearchResponse? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BaseSearchResponseExhaustive? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, int>>? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, int>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.Recommend.BaseSearchResponseFacetsStats2>? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BaseSearchResponseFacetsStats2? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.BaseSearchResponseRedirect? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.RedirectRuleIndexMetadata>? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.SearchPagination? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.MatchLevel? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.HighlightResultOption? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.Recommend.HighlightResult>? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.HighlightResult? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.HighlightResult>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.SnippetResultOption? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.Recommend.SnippetResult>? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.SnippetResult? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.SnippetResult>? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.MatchedGeoLocation? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.Personalization? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RankingInfo? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendHit? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TrendingFacetHit? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendationsHit? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendationsHits? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.RecommendationsHit>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendationsResults? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendModels? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.GlobalRequestScope? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.FacetRequestScope? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RequestScope? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.Condition? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.HideConsequenceObject? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.HideConsequenceObject>? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.PromoteConsequenceObject? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.PromoteConsequenceObject>? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.AutoFacetFilter? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.ParamsConsequence? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.AutoFacetFilter>? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.Consequence? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TimeRange? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendRule? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendRuleMetadata? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.TimeRange>? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.TaskStatus? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.RecommendUpdatedAtResponse? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.GetRecommendationsRequest? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.RecommendationsRequest>? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.SearchRecommendRulesRequest? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.RecommendRule>? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.GetRecommendationsResponse? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Recommend.RecommendationsResults>? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.DeleteRecommendRuleResponse? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.GetRecommendStatusResponse? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Recommend.SearchRecommendRulesResponse? Type146 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.OptionalFilters>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.NumericFilters>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.TagFilters>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.AroundPrecisionFromValueItem>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.SupportedLanguage>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.AlternativesAsExact>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.AdvancedSyntaxFeatures>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.BannerImageUrl>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.Banner>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.ReRankingApplyFilter>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.FacetFilters>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.RedirectRuleIndexMetadata>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.HighlightResult>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.SnippetResult>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.RecommendationsHit>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.HideConsequenceObject>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.PromoteConsequenceObject>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.AutoFacetFilter>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.TimeRange>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.RecommendationsRequest>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.RecommendRule>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Recommend.RecommendationsResults>? ListType25 { get; set; }
    }
}