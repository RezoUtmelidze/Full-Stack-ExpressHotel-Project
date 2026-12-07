using ExpressHotel.Application.Models.Wrappings;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ExpressHotel.Application.Utility
{
    public static class APIResponseUtility
    {
        public static APIResponse BuildAPIResponse(dynamic? data, bool status = true, HttpStatusCode statusCode = HttpStatusCode.OK, List<string>? errors = null) => new APIResponse
        {
            Status = status,
            StatusCode = statusCode,
            Data = data,
            Errors = errors ?? new List<string>()
        };

        public static APIResponse BuildAPIResponse(Exception ex, HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
        {
            var errors = new List<string>();
            errors.Add(ex.Message);
            return BuildAPIResponse(null, false, statusCode, errors);
        }
    }
}
