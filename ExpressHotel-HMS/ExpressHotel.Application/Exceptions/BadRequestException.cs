using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ExpressHotel.Application.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException() { }
        public BadRequestException(string message) : base(message) 
        {
        }
    }
}
