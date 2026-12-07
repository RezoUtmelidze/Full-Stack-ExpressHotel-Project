using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Exceptions
{
    public class InternalInvariantException : Exception
    {
        public InternalInvariantException()
        {
        }
        public InternalInvariantException(string? message) : base(message)
        {
        }
    }
}
