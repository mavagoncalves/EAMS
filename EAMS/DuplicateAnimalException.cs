using System;

namespace EAMS
{
    /// <summary>
    /// Custom exception thrown when a duplicate animal is detected during validation.
    /// </summary>
    public class DuplicateAnimalException : Exception
    {
        public DuplicateAnimalException() : base("A duplicate animal was found in the list.") { }

        public DuplicateAnimalException(string message) : base(message) { }

        public DuplicateAnimalException(string message, Exception innerException) : base(message, innerException) { }
    }
}