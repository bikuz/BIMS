using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AMS.Helpers
{
    public class OperationResult
    {
        public bool Success;
        public string Message;
        public OperationResult()
        {
            Success = true;
            Message = string.Empty;
        }
        public OperationResult(bool Success, string Message)
        {
            this.Success = Success;
            this.Message = Message;
        }
    }
}