using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using ChatModule.Common;
using ChatModule.Constants;
using ChatModule.Helpers;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Protocols;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Services
{
    public class Aws3Services
    {
        private readonly string _bucketName;
        private readonly IAmazonS3 _awsS3Client;
        private converzaContext _context = null;
        private DbOperations dbOperations;
        public Aws3Services(string awsAccessKeyId, string awsSecretAccessKey, string bucketName)
        {
            _bucketName = bucketName;
            _awsS3Client = new AmazonS3Client(awsAccessKeyId, awsSecretAccessKey, RegionEndpoint.APSoutheast1);
        }

        public Aws3Services(converzaContext context)
        {
            _context = context;
            dbOperations = new DbOperations(context);
        }

        public Task<bool> DeleteFileAsync(string fileName, string versionId = "")
        {
            throw new NotImplementedException();
        }

        public async Task<byte[]> DownloadFileAsync(string file)
        {
            MemoryStream ms = null;

            try
            {
                GetObjectRequest getObjectRequest = new GetObjectRequest
                {
                    BucketName = _bucketName,
                    Key = file
                };

                using (var response = await _awsS3Client.GetObjectAsync(getObjectRequest))
                {
                    if (response.HttpStatusCode == HttpStatusCode.OK)
                    {
                        using (ms = new MemoryStream())
                        {
                            await response.ResponseStream.CopyToAsync(ms);
                        }
                    }
                }

                if (ms is null || ms.ToArray().Length < 1)
                    throw new FileNotFoundException(string.Format("The document '{0}' is not found", file));

                return ms.ToArray();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<UploadDocumentsVM>> UploadFileAsync(List<IFormFile> files, string conversationUId)
        {
            string strJson = JsonConvert.SerializeObject(files);
            CommonFunctions.WriteRequestLog(RequestLogMessages.UploadFileAsyncAWS, "ConversationUid:" + conversationUId + " Json:" + strJson);

            List<UploadDocumentsVM> uploadDocumentsList = new List<UploadDocumentsVM>();
            try
            {
                if (files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        UploadDocumentsVM uploadDocuments = new UploadDocumentsVM();

                        string fileName = conversationUId + "_" + Guid.NewGuid() + "." + file.FileName.Split(".").Last();
                        using (var newMemoryStream = new MemoryStream())
                        {
                            file.CopyTo(newMemoryStream);
                            var uploadRequest = new TransferUtilityUploadRequest
                            {
                                InputStream = newMemoryStream,
                                Key = fileName,
                                BucketName = _bucketName,
                            };

                            //Bypass the certificate 

                            var fileTransferUtility = new TransferUtility(_awsS3Client);

                            using (var httpClientHandler = new HttpClientHandler())
                            {
                                httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; };
                                using (var client = new HttpClient(httpClientHandler))
                                {
                                    // Make your request...
                                    await fileTransferUtility.UploadAsync(uploadRequest);
                                }
                            }

                            uploadDocuments.DocumentOrignalName = file.FileName;
                            uploadDocuments.DocumentName = fileName;
                            uploadDocuments.DocumentType = file.ContentType;

                            //if (file.FileName.Split(".").Last().ToLower() == "png" ||
                            //    file.FileName.Split(".").Last().ToLower() == "jpg" ||
                            //    file.FileName.Split(".").Last().ToLower() == "jpeg")
                            //{
                            //    uploadDocuments.DocumentType = "image/";
                            //    uploadDocuments.DocumentType += file.FileName.Split(".").Last();
                            //}
                            //else
                            //{
                            //    uploadDocuments.DocumentType = file.FileName.Split(".").Last();
                            //}

                            uploadDocuments.ErrorCode =1;
                            uploadDocumentsList.Add(uploadDocuments);
                        }
                    }
                }
                else
                {
                    uploadDocumentsList.Add(new UploadDocumentsVM()
                    {
                        ErrorCode=2
                    });
                    return uploadDocumentsList;
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.WriteErrorLog("Upload File ", ex);
                uploadDocumentsList.Add(new UploadDocumentsVM()
                {
                    ErrorCode = 3
                });
            }

            return uploadDocumentsList;
        }

        public async Task<List<UploadDocumentsVM>> UploadFileAsyncNew(List<IFormFile> files, string conversationUId, string tempChatId)
        {
            string strJson = JsonConvert.SerializeObject(files);
            CommonFunctions.WriteRequestLog(RequestLogMessages.UploadFileAsyncAWS, "ConversationUid:" + conversationUId + " Json:" + strJson);

            List<UploadDocumentsVM> uploadDocumentsList = new List<UploadDocumentsVM>();
            try
            {
                if (files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        UploadDocumentsVM uploadDocuments = new UploadDocumentsVM();

                        string fileName = conversationUId + "_" + Guid.NewGuid() + "." + file.FileName.Split(".").Last();
                        using (var newMemoryStream = new MemoryStream())
                        {
                            file.CopyTo(newMemoryStream);
                            var uploadRequest = new TransferUtilityUploadRequest
                            {
                                InputStream = newMemoryStream,
                                Key = fileName,
                                BucketName = _bucketName,
                            };

                            //Bypass the certificate 

                            var fileTransferUtility = new TransferUtility(_awsS3Client);

                            using (var httpClientHandler = new HttpClientHandler())
                            {
                                httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; };
                                using (var client = new HttpClient(httpClientHandler))
                                {
                                    // Make your request...
                                    await fileTransferUtility.UploadAsync(uploadRequest);
                                }
                            }

                            uploadDocuments.DocumentOrignalName = file.FileName;
                            uploadDocuments.DocumentName = fileName;
                            uploadDocuments.DocumentType = file.ContentType;

                            //if (file.FileName.Split(".").Last().ToLower() == "png" ||
                            //    file.FileName.Split(".").Last().ToLower() == "jpg" ||
                            //    file.FileName.Split(".").Last().ToLower() == "jpeg")
                            //{
                            //    uploadDocuments.DocumentType = "image/";
                            //    uploadDocuments.DocumentType += file.FileName.Split(".").Last();
                            //}
                            //else
                            //{
                            //    uploadDocuments.DocumentType = file.FileName.Split(".").Last();
                            //}
                            uploadDocuments.ErrorCode = 1;
                            uploadDocuments.TempChatId = tempChatId;
                            uploadDocumentsList.Add(uploadDocuments);
                        }
                    }
                }
                else
                {
                    uploadDocumentsList.Add(new UploadDocumentsVM()
                    {
                        ErrorCode = 2, 
                        TempChatId = tempChatId
                    });
                    return uploadDocumentsList;
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.WriteErrorLog("Upload File ", ex);
                uploadDocumentsList.Add(new UploadDocumentsVM()
                {
                    ErrorCode = 3
                });
            }

            return uploadDocumentsList;
        }

        public void DownloadFile(string url, string name, string ext)
        {
           
            // Upload file to S3 bucket
            PutObjectRequest request = new PutObjectRequest
            {
                BucketName = "your-bucket-name",
                Key = "filename.jpg",
                FilePath = url
            };
            _awsS3Client.PutObjectAsync(request).Wait();

            Console.WriteLine("File uploaded to S3 successfully!");
        }
        public async Task UploadImageAsync(byte[] imageBytes, string bucketName, string keyName)
        {
            try
            {               
                using (var stream = new MemoryStream(imageBytes))
                {
                    var uploadRequest = new PutObjectRequest
                    {
                        BucketName = bucketName,
                        Key = keyName,
                        InputStream = stream
                    };

                    await _awsS3Client.PutObjectAsync(uploadRequest);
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
