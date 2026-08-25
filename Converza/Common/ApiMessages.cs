using System;
using System.Collections.Generic;
using System.Text;

namespace Converza.Common
{
    public static class ApiMessages
    {
        public static string TokenExpired = $"Token Expired";
        public static string Success = $"Success";
        public static string Failure = $"Failure";
        public static string FailedToSaveData = "$Failed to save data";
        public static string NoDataFound = $"No Data Found";
        public static string FailedToUpdateData = $"Failed to update data";
        public static string SomethingWentWrong = $"Something Went Wrong!";
        public static string ConversationStatusUpdatedSuccess = $"Conversation status Updated successfully";
        public static string ConversationStatusUpdatedFailed = $"Failed to Updated Conversation status";
        public static string NotFound = $"Not Found";
        public static string FileHasNoDataToUpload = $"File has no data to upload";
        public static string ErrorOccuredWhileUploadingFiles = $"Error occoured while uploading files";
        public static string CheckAwsCredentials = $"Please check the AWS Credentials.";
        public static string InvalidChannelId = $"Invalid Channel Id";
        public static string NoPreviousChat = $"no previous chat found against this client";
        public static string RoleAlreadyExists = $"A role by this name already exists.";
        public static string ErrorFetchingData = $"Error occured while fatching data";
    }
}
