
#nullable enable

namespace Algolia.Recommend
{
    /// <summary>
    /// Parameters for filtering the recommendations.
    /// </summary>
    public sealed partial class RecommendedForYouQueryParameters
    {
        /// <summary>
        /// Unique pseudonymous or anonymous user identifier.<br/>
        /// This helps with analytics and click and conversion events.<br/>
        /// For more information, see [user token](https://www.algolia.com/doc/guides/sending-events/concepts/usertoken).<br/>
        /// Example: test-user-123
        /// </summary>
        /// <example>test-user-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userToken")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserToken { get; set; }

        /// <summary>
        /// Filter expression to only include items that match the filter criteria in the response.<br/>
        /// You can use these filter expressions:<br/>
        /// - **Numeric filters.** `&lt;facet&gt; &lt;op&gt; &lt;number&gt;`, where `&lt;op&gt;` is one of `&lt;`, `&lt;=`, `=`, `!=`, `&gt;`, `&gt;=`.<br/>
        /// - **Ranges.** `&lt;facet&gt;:&lt;lower&gt; TO &lt;upper&gt;`, where `&lt;lower&gt;` and `&lt;upper&gt;` are the lower and upper limits of the range (inclusive).<br/>
        /// - **Facet filters.** `&lt;facet&gt;:&lt;value&gt;`, where `&lt;facet&gt;` is a facet attribute (case-sensitive) and `&lt;value&gt;` a facet value.<br/>
        /// - **Tag filters.** `_tags:&lt;value&gt;` or just `&lt;value&gt;` (case-sensitive).<br/>
        /// - **Boolean filters.** `&lt;facet&gt;: true | false`.<br/>
        /// You can combine filters with `AND`, `OR`, and `NOT` operators with the following restrictions:<br/>
        /// - You can only combine filters of the same type with `OR`.<br/>
        ///   **Not supported:** `facet:value OR num &gt; 3`.<br/>
        /// - You can't use `NOT` with combinations of filters.<br/>
        ///   **Not supported:** `NOT(facet:value OR facet:value)`<br/>
        /// - You can't combine conjunctions (`AND`) with `OR`.<br/>
        ///   **Not supported:** `facet:value OR (facet:value AND facet:value)`<br/>
        /// Use quotes if the facet attribute name or facet value contains spaces, keywords (`OR`, `AND`, `NOT`), or quotes.<br/>
        /// If a facet attribute is an array, the filter matches if it matches at least one element of the array.<br/>
        /// For more information, see [Filters](https://www.algolia.com/doc/guides/managing-results/refine-results/filtering).<br/>
        /// Example: (category:Book OR category:Ebook) AND _tags:published
        /// </summary>
        /// <example>(category:Book OR category:Ebook) AND _tags:published</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("filters")]
        public string? Filters { get; set; }

        /// <summary>
        /// Filter the search by facet values, so that only records with the same facet values are retrieved.<br/>
        /// **Prefer using the `filters` parameter, which supports all filter types and combinations with boolean operators.**<br/>
        /// - `[filter1, filter2]` is interpreted as `filter1 AND filter2`.<br/>
        /// - `[[filter1, filter2], filter3]` is interpreted as `filter1 OR filter2 AND filter3`.<br/>
        /// - `facet:-value` is interpreted as `NOT facet:value`.<br/>
        /// While it's best to avoid attributes that start with a `-`, you can still filter them by escaping with a backslash:<br/>
        /// `facet:\-value`.<br/>
        /// Example: [[category:Book, category:-Movie], author:John Doe]
        /// </summary>
        /// <example>[[category:Book, category:-Movie], author:John Doe]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("facetFilters")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Algolia.Recommend.JsonConverters.FacetFiltersJsonConverter))]
        public global::Algolia.Recommend.FacetFilters? FacetFilters { get; set; }

        /// <summary>
        /// Filter by numeric facets.<br/>
        /// **Prefer using the `filters` parameter, which supports all filter types and combinations with boolean operators.**<br/>
        /// You can use numeric comparison operators: `&lt;`, `&lt;=`, `=`, `!=`, `&gt;`, `&gt;=`.<br/>
        /// Comparisons are precise up to 3 decimals.<br/>
        /// You can also provide ranges: `facet:&lt;lower&gt; TO &lt;upper&gt;`. The range includes the lower and upper boundaries.<br/>
        /// The same combination rules apply as for `facetFilters`.<br/>
        /// Example: [[inStock = 1, deliveryDate &lt; 1441755506], price &lt; 1000]
        /// </summary>
        /// <example>[[inStock = 1, deliveryDate &lt; 1441755506], price &lt; 1000]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("numericFilters")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Algolia.Recommend.JsonConverters.NumericFiltersJsonConverter))]
        public global::Algolia.Recommend.NumericFilters? NumericFilters { get; set; }

        /// <summary>
        /// Filter the search by values of the special `_tags` attribute.<br/>
        /// **Prefer using the `filters` parameter, which supports all filter types and combinations with boolean operators.**<br/>
        /// Different from regular facets, `_tags` can only be used for filtering (including or excluding records).<br/>
        /// You won't get a facet count.<br/>
        /// The same combination and escaping rules apply as for `facetFilters`.<br/>
        /// Example: [[Book, Movie], SciFi]
        /// </summary>
        /// <example>[[Book, Movie], SciFi]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tagFilters")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Algolia.Recommend.JsonConverters.TagFiltersJsonConverter))]
        public global::Algolia.Recommend.TagFilters? TagFilters { get; set; }

        /// <summary>
        /// Attributes to include in the API response.<br/>
        /// To reduce the size of your response, you can retrieve only some of the attributes.<br/>
        /// Attribute names are case-sensitive<br/>
        /// - `*` retrieves all attributes, except attributes included in the `customRanking` and `unretrievableAttributes` settings.<br/>
        /// - To retrieve all attributes except a specific one, prefix the attribute with a dash and combine it with the `*`: `["*", "-ATTRIBUTE"]`.<br/>
        /// - The `objectID` attribute is always included.<br/>
        /// Default Value: [*]<br/>
        /// Example: [author, title, content]
        /// </summary>
        /// <example>[author, title, content]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("attributesToRetrieve")]
        public global::System.Collections.Generic.IList<string>? AttributesToRetrieve { get; set; }

        /// <summary>
        /// Whether this search will be included in Analytics.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analytics")]
        public bool? Analytics { get; set; }

        /// <summary>
        /// Whether to include a `queryID` attribute in the response.<br/>
        /// The query ID is a unique identifier for a search query and is required for tracking [click and conversion events](https://www.algolia.com/doc/guides/sending-events/getting-started).<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clickAnalytics")]
        public bool? ClickAnalytics { get; set; }

        /// <summary>
        /// Tags to apply to the query for [segmenting analytics data](https://www.algolia.com/doc/guides/search-analytics/guides/segments).<br/>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analyticsTags")]
        public global::System.Collections.Generic.IList<string>? AnalyticsTags { get; set; }

        /// <summary>
        /// Whether to enable rules.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableRules")]
        public bool? EnableRules { get; set; }

        /// <summary>
        /// Assigns a rule context to the search query.<br/>
        /// [Rule contexts](https://www.algolia.com/doc/guides/managing-results/rules/rules-overview/how-to/customize-search-results-by-platform/#assign-context) are strings that you can use to trigger matching rules.<br/>
        /// Default Value: []<br/>
        /// Example: [mobile]
        /// </summary>
        /// <example>[mobile]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ruleContexts")]
        public global::System.Collections.Generic.IList<string>? RuleContexts { get; set; }

        /// <summary>
        /// Whether the search response should include detailed ranking information.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("getRankingInfo")]
        public bool? GetRankingInfo { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RecommendedForYouQueryParameters" /> class.
        /// </summary>
        /// <param name="userToken">
        /// Unique pseudonymous or anonymous user identifier.<br/>
        /// This helps with analytics and click and conversion events.<br/>
        /// For more information, see [user token](https://www.algolia.com/doc/guides/sending-events/concepts/usertoken).<br/>
        /// Example: test-user-123
        /// </param>
        /// <param name="filters">
        /// Filter expression to only include items that match the filter criteria in the response.<br/>
        /// You can use these filter expressions:<br/>
        /// - **Numeric filters.** `&lt;facet&gt; &lt;op&gt; &lt;number&gt;`, where `&lt;op&gt;` is one of `&lt;`, `&lt;=`, `=`, `!=`, `&gt;`, `&gt;=`.<br/>
        /// - **Ranges.** `&lt;facet&gt;:&lt;lower&gt; TO &lt;upper&gt;`, where `&lt;lower&gt;` and `&lt;upper&gt;` are the lower and upper limits of the range (inclusive).<br/>
        /// - **Facet filters.** `&lt;facet&gt;:&lt;value&gt;`, where `&lt;facet&gt;` is a facet attribute (case-sensitive) and `&lt;value&gt;` a facet value.<br/>
        /// - **Tag filters.** `_tags:&lt;value&gt;` or just `&lt;value&gt;` (case-sensitive).<br/>
        /// - **Boolean filters.** `&lt;facet&gt;: true | false`.<br/>
        /// You can combine filters with `AND`, `OR`, and `NOT` operators with the following restrictions:<br/>
        /// - You can only combine filters of the same type with `OR`.<br/>
        ///   **Not supported:** `facet:value OR num &gt; 3`.<br/>
        /// - You can't use `NOT` with combinations of filters.<br/>
        ///   **Not supported:** `NOT(facet:value OR facet:value)`<br/>
        /// - You can't combine conjunctions (`AND`) with `OR`.<br/>
        ///   **Not supported:** `facet:value OR (facet:value AND facet:value)`<br/>
        /// Use quotes if the facet attribute name or facet value contains spaces, keywords (`OR`, `AND`, `NOT`), or quotes.<br/>
        /// If a facet attribute is an array, the filter matches if it matches at least one element of the array.<br/>
        /// For more information, see [Filters](https://www.algolia.com/doc/guides/managing-results/refine-results/filtering).<br/>
        /// Example: (category:Book OR category:Ebook) AND _tags:published
        /// </param>
        /// <param name="facetFilters">
        /// Filter the search by facet values, so that only records with the same facet values are retrieved.<br/>
        /// **Prefer using the `filters` parameter, which supports all filter types and combinations with boolean operators.**<br/>
        /// - `[filter1, filter2]` is interpreted as `filter1 AND filter2`.<br/>
        /// - `[[filter1, filter2], filter3]` is interpreted as `filter1 OR filter2 AND filter3`.<br/>
        /// - `facet:-value` is interpreted as `NOT facet:value`.<br/>
        /// While it's best to avoid attributes that start with a `-`, you can still filter them by escaping with a backslash:<br/>
        /// `facet:\-value`.<br/>
        /// Example: [[category:Book, category:-Movie], author:John Doe]
        /// </param>
        /// <param name="numericFilters">
        /// Filter by numeric facets.<br/>
        /// **Prefer using the `filters` parameter, which supports all filter types and combinations with boolean operators.**<br/>
        /// You can use numeric comparison operators: `&lt;`, `&lt;=`, `=`, `!=`, `&gt;`, `&gt;=`.<br/>
        /// Comparisons are precise up to 3 decimals.<br/>
        /// You can also provide ranges: `facet:&lt;lower&gt; TO &lt;upper&gt;`. The range includes the lower and upper boundaries.<br/>
        /// The same combination rules apply as for `facetFilters`.<br/>
        /// Example: [[inStock = 1, deliveryDate &lt; 1441755506], price &lt; 1000]
        /// </param>
        /// <param name="tagFilters">
        /// Filter the search by values of the special `_tags` attribute.<br/>
        /// **Prefer using the `filters` parameter, which supports all filter types and combinations with boolean operators.**<br/>
        /// Different from regular facets, `_tags` can only be used for filtering (including or excluding records).<br/>
        /// You won't get a facet count.<br/>
        /// The same combination and escaping rules apply as for `facetFilters`.<br/>
        /// Example: [[Book, Movie], SciFi]
        /// </param>
        /// <param name="attributesToRetrieve">
        /// Attributes to include in the API response.<br/>
        /// To reduce the size of your response, you can retrieve only some of the attributes.<br/>
        /// Attribute names are case-sensitive<br/>
        /// - `*` retrieves all attributes, except attributes included in the `customRanking` and `unretrievableAttributes` settings.<br/>
        /// - To retrieve all attributes except a specific one, prefix the attribute with a dash and combine it with the `*`: `["*", "-ATTRIBUTE"]`.<br/>
        /// - The `objectID` attribute is always included.<br/>
        /// Default Value: [*]<br/>
        /// Example: [author, title, content]
        /// </param>
        /// <param name="analytics">
        /// Whether this search will be included in Analytics.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="clickAnalytics">
        /// Whether to include a `queryID` attribute in the response.<br/>
        /// The query ID is a unique identifier for a search query and is required for tracking [click and conversion events](https://www.algolia.com/doc/guides/sending-events/getting-started).<br/>
        /// Default Value: false
        /// </param>
        /// <param name="analyticsTags">
        /// Tags to apply to the query for [segmenting analytics data](https://www.algolia.com/doc/guides/search-analytics/guides/segments).<br/>
        /// Default Value: []
        /// </param>
        /// <param name="enableRules">
        /// Whether to enable rules.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="ruleContexts">
        /// Assigns a rule context to the search query.<br/>
        /// [Rule contexts](https://www.algolia.com/doc/guides/managing-results/rules/rules-overview/how-to/customize-search-results-by-platform/#assign-context) are strings that you can use to trigger matching rules.<br/>
        /// Default Value: []<br/>
        /// Example: [mobile]
        /// </param>
        /// <param name="getRankingInfo">
        /// Whether the search response should include detailed ranking information.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RecommendedForYouQueryParameters(
            string userToken,
            string? filters,
            global::Algolia.Recommend.FacetFilters? facetFilters,
            global::Algolia.Recommend.NumericFilters? numericFilters,
            global::Algolia.Recommend.TagFilters? tagFilters,
            global::System.Collections.Generic.IList<string>? attributesToRetrieve,
            bool? analytics,
            bool? clickAnalytics,
            global::System.Collections.Generic.IList<string>? analyticsTags,
            bool? enableRules,
            global::System.Collections.Generic.IList<string>? ruleContexts,
            bool? getRankingInfo)
        {
            this.UserToken = userToken ?? throw new global::System.ArgumentNullException(nameof(userToken));
            this.Filters = filters;
            this.FacetFilters = facetFilters;
            this.NumericFilters = numericFilters;
            this.TagFilters = tagFilters;
            this.AttributesToRetrieve = attributesToRetrieve;
            this.Analytics = analytics;
            this.ClickAnalytics = clickAnalytics;
            this.AnalyticsTags = analyticsTags;
            this.EnableRules = enableRules;
            this.RuleContexts = ruleContexts;
            this.GetRankingInfo = getRankingInfo;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecommendedForYouQueryParameters" /> class.
        /// </summary>
        public RecommendedForYouQueryParameters()
        {
        }

    }
}