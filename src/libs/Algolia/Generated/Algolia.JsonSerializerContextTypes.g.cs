
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Algolia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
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
        public global::Algolia.AttributeToUpdate? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BuiltInOperation? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ErrorBase? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchParamsString? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchParamsQuery? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.FacetFilters? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.FacetFilters>? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.OptionalFilters? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.OptionalFilters>? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.NumericFilters? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.NumericFilters>? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.TagFilters? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.TagFilters>? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AroundRadiusAll? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AroundRadius? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.AroundPrecisionFromValueItem>? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AroundPrecisionFromValueItem? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AroundPrecision? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.InsideBoundingBox? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SupportedLanguage? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.SupportedLanguage>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BaseSearchParamsWithoutQuery? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BaseSearchParams? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.TypoToleranceEnum? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.TypoTolerance? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BooleanString? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.IgnorePlurals? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.RemoveStopWords? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.QueryType? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.RemoveWordsIfNoResults? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Mode? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SemanticSearch? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.OptionalWords? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ExactOnSingleWordQuery? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AlternativesAsExact? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.AlternativesAsExact>? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AdvancedSyntaxFeatures? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.AdvancedSyntaxFeatures>? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Distinct? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AttributeCriteriaComputedBy? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Facets? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SortRemainingBy? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Value? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.Value>? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.FacetOrdering? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.RedirectURL? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BannerImageUrl? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BannerImage? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.BannerImageUrl>? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BannerLink? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Banner? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Banner>? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ResultCard? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Widgets? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.RenderingContent? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ReRankingApplyFilter? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.ReRankingApplyFilter>? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.IndexSettingsAsSearchParams? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchParamsAllowReRanking? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchParamsDisableNeuralSearch? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchParamsObject? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchParams? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.RedirectRuleIndexMetadata? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.RedirectRuleIndexMetadataData? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.UserData? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BaseSearchResponse? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BaseSearchResponseExhaustive? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, int>>? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, int>? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.BaseSearchResponseFacetsStats2>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BaseSearchResponseFacetsStats2? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BaseSearchResponseRedirect? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.RedirectRuleIndexMetadata>? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchPagination? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.MatchLevel? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.HighlightResultOption? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.HighlightResult>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.HighlightResult? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.HighlightResult>? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SnippetResultOption? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.SnippetResult>? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SnippetResult? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.SnippetResult>? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.MatchedGeoLocation? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Personalization? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.RankingInfo? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Hit? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.QueryCategorizationType? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.CategoryPredictionBin? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.HierarchyPathEntry? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.CategoryPrediction? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.HierarchyPathEntry>? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AutoFilteringFilterEntry? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AutoFilteringResult? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.AutoFilteringFilterEntry>? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.QueryCategorization? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.CategoryPrediction>? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ResponseExtensions? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchHits? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Hit>? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchResponse? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchTypeDefault? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchExtensionsQueryCategorization? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchExtensions? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchForHitsSettings? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchForHits? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchTypeFacet? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchForFacetsSettings? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchForFacets? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchQuery? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchStrategy? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchForFacetValuesResponse? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.SearchForFacetValuesResponseFacetHit>? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchForFacetValuesResponseFacetHit? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchResponsePartial? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchResponsePartialVariant3? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchResult? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Cursor? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BrowseParamsConfig? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BrowseParams? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BrowsePagination? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BrowseResponse? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DeleteByParams? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.UpdatedAtResponse? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Action? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BatchWriteParams? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.BatchWriteParamsRequest>? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BatchWriteParamsRequest? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BatchResponse? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BaseIndexSettings? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, string>>? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.IndexSettings? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.WithPrimary? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SettingsResponse? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SynonymType? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SynonymHit? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.SynonymHit>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchSynonymsResponse? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BaseGetApiKeyResponse? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Acl? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ApiKey? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Acl>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetApiKeyResponse? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AddApiKeyResponse? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Anchoring? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Condition? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.EditType? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Edit? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ConsequenceQueryObject? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Edit>? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ConsequenceQuery? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AutomaticFacetFilter? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AutomaticFacetFilters? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.AutomaticFacetFilter>? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Params? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ConsequenceParams? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.PromoteObjectIDs? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.PromoteObjectID? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Promote? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Consequence? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Promote>? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.ConsequenceHideItem>? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ConsequenceHideItem? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ConsequenceRedirect? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.TimeRange? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Rule? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Condition>? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.TimeRange>? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DictionaryType? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DictionaryAction? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DictionaryEntryState? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DictionaryEntryType? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DictionaryEntry? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchDictionaryEntriesResponse? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.DictionaryEntry>? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, bool>? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.StandardEntries? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DictionaryLanguageVariant1? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Languages? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.UserId? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Source? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Source>? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.LogType? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.TaskStatus? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetTaskResponse? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.OperationType? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ScopeType? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.FetchedIndexAbTestTarget? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.FetchedIndexAbTestVariant? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.FetchedIndexAbTest? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.FetchedIndexAbTestVariant>? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.FetchedIndex? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ListIndicesResponse? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.FetchedIndex>? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ApiKeyOperation? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SecuredApiKeyRestrictions? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ReplaceAllObjectsResponse? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.BatchResponse>? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.EventStatusEnum? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.EventType? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.Event? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.WatchResponse? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Event>? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ReplaceAllObjectsWithTransformationResponse? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.WatchResponse>? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BuiltInOperationType? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BuiltInOperationValue? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchRequest? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.SearchQuery>? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchForFacetValuesRequest? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.MultipleBatchRequest? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.MultipleBatchRequestRequest>? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.MultipleBatchRequestRequest? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetObjectsRequest? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.GetObjectsRequestRequest>? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetObjectsRequestRequest? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchSynonymsRequest? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.Rule>? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchRulesRequest? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BatchDictionaryEntriesRequest? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.BatchDictionaryEntriesRequestRequest>? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BatchDictionaryEntriesRequestRequest? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchDictionaryEntriesRequest? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SetDictionarySettingsRequest? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AssignUserIdRequest? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BatchAssignUserIdsRequest? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchUserIdsRequest? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.OperationIndexRequest? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.ScopeType>? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchResponse2? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.SearchResult>? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SaveObjectResponse? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DeleteIndexResponse? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AddOrUpdateObjectResponse? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DeleteObjectResponse? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.PartialUpdateObjectResponse? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.MultipleBatchResponse? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, long>? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetObjectsResponse? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SaveSynonymResponse? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DeleteSynonymResponse? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ListApiKeysResponse? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.GetApiKeyResponse>? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.UpdateApiKeyResponse? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DeleteApiKeyResponse? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchRulesResponse? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetDictionarySettingsResponse? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Algolia.Languages>? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AssignUserIdResponse? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ListUserIdsResponse? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.UserId>? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.BatchAssignUserIdsResponse? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetTopUserIdsResponse? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::Algolia.UserId>>>? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::Algolia.UserId>>? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.RemoveUserIdResponse? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ListClustersResponse? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchUserIdsResponse? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.SearchUserIdsResponseHit>? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchUserIdsResponseHit? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.SearchUserIdsResponseHitHighlightResult? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.HasPendingMappingsResponse? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.ReplaceSourcesResponse? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.AppendSourceResponse? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.DeleteSourceResponse? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetLogsResponse? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.GetLogsResponseLog>? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetLogsResponseLog? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Algolia.GetLogsResponseLogInnerQuerie>? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Algolia.GetLogsResponseLogInnerQuerie? Type280 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.FacetFilters>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.OptionalFilters>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.NumericFilters>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.TagFilters>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.AroundPrecisionFromValueItem>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.SupportedLanguage>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.AlternativesAsExact>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.AdvancedSyntaxFeatures>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.BannerImageUrl>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Banner>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.ReRankingApplyFilter>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.RedirectRuleIndexMetadata>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.HighlightResult>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.SnippetResult>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.HierarchyPathEntry>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.AutoFilteringFilterEntry>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.CategoryPrediction>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Hit>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.SearchForFacetValuesResponseFacetHit>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.BatchWriteParamsRequest>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.SynonymHit>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Acl>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Edit>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.AutomaticFacetFilter>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Promote>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.ConsequenceHideItem>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Condition>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.TimeRange>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.DictionaryEntry>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Source>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.FetchedIndexAbTestVariant>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.FetchedIndex>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.BatchResponse>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Event>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.WatchResponse>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.SearchQuery>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.MultipleBatchRequestRequest>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.GetObjectsRequestRequest>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.Rule>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.BatchDictionaryEntriesRequestRequest>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.ScopeType>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.SearchResult>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.GetApiKeyResponse>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.UserId>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Algolia.UserId>>>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Algolia.UserId>>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.SearchUserIdsResponseHit>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.GetLogsResponseLog>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Algolia.GetLogsResponseLogInnerQuerie>? ListType52 { get; set; }
    }
}