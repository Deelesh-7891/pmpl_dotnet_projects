using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace System
{
    public static class Rewrite
    {
        public static bool IsExcludedRequest(string request)
        {
            if (request.Contains(".css") ||
                request.Contains(".js") ||
                request.Contains(".png") ||
                request.Contains(".gif") ||
                request.Contains(".jpg") ||
                request.Contains(".jpeg") ||
                request.Contains(".jpe") ||
                request.Contains(".mov") ||
                request.Contains(".swf") ||
                request.Contains(".bmp") ||
                request.Contains(".ashx") ||
                request.Contains(".asmx") ||
                request.Contains(".xml"))
                return true;
            return false;
        }
    }
}