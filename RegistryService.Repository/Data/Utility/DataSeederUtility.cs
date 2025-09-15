using Amazon.S3;
using Amazon.S3.Model;

namespace RegistryService.Data.Utility
{
    public static class DataSeederUtility
    {
        public static async Task<string> SeedData(IAmazonS3 amazonS3, string jsonFile)
        {
            var bucketName = Constants.Constants.BucketName;
            string data = string.Empty;
            if (!string.IsNullOrEmpty(bucketName))
            {
                var request = new GetObjectRequest()
                {
                    BucketName = bucketName,
                    Key = jsonFile
                };
                using (GetObjectResponse response = await amazonS3.GetObjectAsync(request))
                using (StreamReader reader = new StreamReader(response.ResponseStream))
                {
                    data = reader.ReadToEnd(); // Now you process the response body.
                }
            }
            return data;
        }
    }
}
