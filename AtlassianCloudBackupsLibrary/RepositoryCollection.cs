namespace AtlassianCloudBackupsLibrary
{
    using System.Collections.Generic;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// A collection of BitBucket repositories with factory methods for JSON deserialization.
    /// </summary>
    public class RepositoryCollection : List<BitBucketRepository>
    {
        /// <summary>
        /// Creates a RepositoryCollection from a BitBucket API JSON response.
        /// </summary>
        /// <param name="json">JSON string from BitBucket API containing repository data</param>
        /// <returns>A populated RepositoryCollection</returns>
        public static RepositoryCollection CreateFromJson(string json)
        {
            var collection = new RepositoryCollection();

            if (string.IsNullOrWhiteSpace(json))
            {
                return collection;
            }

            try
            {
                var jsonObject = JObject.Parse(json);
                var values = jsonObject["values"];

                if (values != null)
                {
                    foreach (var repo in values)
                    {
                        collection.Add(BitBucketRepository.Create(repo));
                    }
                }
            }
            catch (Newtonsoft.Json.JsonException)
            {
                // Return empty collection if JSON parsing fails
            }

            return collection;
        }
    }
}
