
#nullable enable

namespace Algolia.Recommend
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RecommendedForYouQuery
    {
        /// <summary>
        /// Index name (case-sensitive).<br/>
        /// Example: products
        /// </summary>
        /// <example>products</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("indexName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IndexName { get; set; }

        /// <summary>
        /// Minimum score a recommendation must have to be included in the response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Threshold { get; set; }

        /// <summary>
        /// Maximum number of recommendations to retrieve.<br/>
        /// By default, all recommendations are returned and no fallback request is made.<br/>
        /// Depending on the available recommendations and the other request parameters,<br/>
        /// the actual number of recommendations may be lower than this value.<br/>
        /// Default Value: 30
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxRecommendations")]
        public int? MaxRecommendations { get; set; }

        /// <summary>
        /// Recommended for you model.<br/>
        /// This model recommends items based on the personalization profile of the user with the ID `userToken`.<br/>
        /// Users without a profile get no recommendations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Algolia.Recommend.JsonConverters.RecommendedForYouModelJsonConverter))]
        public global::Algolia.Recommend.RecommendedForYouModel Model { get; set; }

        /// <summary>
        /// Parameters for filtering the recommendations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("queryParameters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Algolia.Recommend.RecommendedForYouQueryParameters QueryParameters { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RecommendedForYouQuery" /> class.
        /// </summary>
        /// <param name="indexName">
        /// Index name (case-sensitive).<br/>
        /// Example: products
        /// </param>
        /// <param name="threshold">
        /// Minimum score a recommendation must have to be included in the response.
        /// </param>
        /// <param name="queryParameters">
        /// Parameters for filtering the recommendations.
        /// </param>
        /// <param name="maxRecommendations">
        /// Maximum number of recommendations to retrieve.<br/>
        /// By default, all recommendations are returned and no fallback request is made.<br/>
        /// Depending on the available recommendations and the other request parameters,<br/>
        /// the actual number of recommendations may be lower than this value.<br/>
        /// Default Value: 30
        /// </param>
        /// <param name="model">
        /// Recommended for you model.<br/>
        /// This model recommends items based on the personalization profile of the user with the ID `userToken`.<br/>
        /// Users without a profile get no recommendations.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RecommendedForYouQuery(
            string indexName,
            double threshold,
            global::Algolia.Recommend.RecommendedForYouQueryParameters queryParameters,
            int? maxRecommendations,
            global::Algolia.Recommend.RecommendedForYouModel model)
        {
            this.IndexName = indexName ?? throw new global::System.ArgumentNullException(nameof(indexName));
            this.Threshold = threshold;
            this.MaxRecommendations = maxRecommendations;
            this.Model = model;
            this.QueryParameters = queryParameters ?? throw new global::System.ArgumentNullException(nameof(queryParameters));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecommendedForYouQuery" /> class.
        /// </summary>
        public RecommendedForYouQuery()
        {
        }

    }
}