using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ExpressHotel.Application.Models.Wrappings
{
    public record APIResponse
    {
        public bool Status { get; init; }
        public HttpStatusCode StatusCode { get; init; }
        public dynamic? Data { get; init; }
        public List<string>? Errors { get; init; }
    }
}
