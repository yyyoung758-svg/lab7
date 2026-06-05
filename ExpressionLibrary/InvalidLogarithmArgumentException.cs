using System;

namespace ExpressionLibrary
{
    public class InvalidLogarithmArgumentException : Exception
    {
        public InvalidLogarithmArgumentException()
        {
        }

        public InvalidLogarithmArgumentException(string message)
            : base(message)
        {
        }
    }
}
