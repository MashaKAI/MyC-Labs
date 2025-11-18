using System;
// Машка це твій клас виняток шо тобі треба по завданню

namespace BLL.Exceptions
{
    public class DataValidationException : Exception
    {
        public DataValidationException() { }
        public DataValidationException(string message) : base(message) { }
        public DataValidationException(string message, Exception inner) : base(message, inner) { }
    }
}