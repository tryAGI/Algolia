
#nullable enable

namespace Algolia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SearchParamsDisableNeuralSearch
    {
        /// <summary>
        /// Whether to disable NeuralSearch for this search.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disableNeuralSearch")]
        public bool? DisableNeuralSearch { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchParamsDisableNeuralSearch" /> class.
        /// </summary>
        /// <param name="disableNeuralSearch">
        /// Whether to disable NeuralSearch for this search.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchParamsDisableNeuralSearch(
            bool? disableNeuralSearch)
        {
            this.DisableNeuralSearch = disableNeuralSearch;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchParamsDisableNeuralSearch" /> class.
        /// </summary>
        public SearchParamsDisableNeuralSearch()
        {
        }

    }
}