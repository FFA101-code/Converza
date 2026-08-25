using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using DataAccessLayer.CommonFunctions;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ChatModule.Helpers
{
    public class AmazonS3Helper
    {
        // Upload file to S3 bucket
        public static async Task UploadMediaToS3Async(byte[] imageBytes, string keyName)
        {
            try
            {
                AmazonS3Client aws3Services = new AmazonS3Client(CommonFunctions.AwsS3AccessKey, CommonFunctions.AwsS3SecretKey, RegionEndpoint.APSoutheast1);
                using (var stream = new MemoryStream(imageBytes))
                {
                    var uploadRequest = new PutObjectRequest
                    {
                        BucketName = CommonFunctions.AwsS3BucketName,
                        Key = keyName,
                        InputStream = stream
                    };

                    await aws3Services.PutObjectAsync(uploadRequest);
                }
            }
            catch (AmazonS3Exception e)
            {
                // Catch specific AmazonS3Exception's here
            }
            catch (Exception e)
            {
                // Catch other exceptions here
            }
        }
    }
}

