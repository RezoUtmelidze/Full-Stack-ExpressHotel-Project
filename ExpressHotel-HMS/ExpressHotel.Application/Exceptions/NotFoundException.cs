using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException() { }
        public NotFoundException(string message) : base(message) { }
    }
}
