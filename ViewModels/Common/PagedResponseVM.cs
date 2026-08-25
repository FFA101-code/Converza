using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Common
{
    public class PagedResponse<T> : Response<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }   
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }

        public PagedResponse(T result, int pageNumber, int pageSize)
        {
            this.PageNumber = pageNumber;
            this.PageSize = pageSize;
            this.Result = result;
            this.Message = string.Empty;
            this.IsSuccess = true;
        }
    }
    public class Response<T>
    {
        public Response()
        {
        }
        public Response(T result)
        {
            IsSuccess = true;
            Message = string.Empty;
            Result = result;
        }
        public T Result { get; set; }
        public bool IsSuccess { get; set; } 
        public string Message { get; set; }
    }
    public class PaginationFilter
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public long AgentId { get; set; }
        public bool IsAdmin { get; set; }
        public int Status { get; set; }
        public string conversationUId { get; set; }

        public PaginationFilter()
        {
            this.PageNumber = 1;
            this.PageSize = 10;
        }
        public PaginationFilter(int pageNumber, int pageSize)
        {
            this.PageNumber = pageNumber < 1 ? 1 : pageNumber;
            this.PageSize = pageSize;
        }
    }


    public class CustomerFilter
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public long CustomerId { get; set; }
        public string conversationUId { get; set; }

        public CustomerFilter()
        {
            this.PageNumber = 1;
            this.PageSize = 10;
        }
        public CustomerFilter(int pageNumber, int pageSize)
        {
            this.PageNumber = pageNumber < 1 ? 1 : pageNumber;
            this.PageSize = pageSize;
        }
    }

}
