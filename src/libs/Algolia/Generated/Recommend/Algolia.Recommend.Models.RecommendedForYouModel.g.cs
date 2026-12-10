
#nullable enable

namespace Algolia.Recommend
{
    /// <summary>
    /// Recommended for you model.<br/>
    /// This model recommends items based on the personalization profile of the user with the ID `userToken`.<br/>
    /// Users without a profile get no recommendations.
    /// </summary>
    public enum RecommendedForYouModel
    {
        /// <summary>
        ///
        /// </summary>
        RecommendedForYou,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RecommendedForYouModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RecommendedForYouModel value)
        {
            return value switch
            {
                RecommendedForYouModel.RecommendedForYou => "recommended-for-you",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RecommendedForYouModel? ToEnum(string value)
        {
            return value switch
            {
                "recommended-for-you" => RecommendedForYouModel.RecommendedForYou,
                _ => null,
            };
        }
    }
}