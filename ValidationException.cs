using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrackingMeasurementsApp
{
    public class ValidationException : Exception
    {
        public ValidationException() { }

        public ValidationException(string message) : base(message)
        {
        }

        public ValidationException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}