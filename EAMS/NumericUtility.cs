namespace EAMS
{
    /// <summary>
    /// Utility class providing helper methods for numerical conversions and validations.
    /// </summary>
    public static class NumericUtility
    {
        /// <summary>
        /// Attempts to convert a string to an integer.
        /// </summary>
        /// <param name="input">The string to convert.</param>
        /// <returns>A tuple containing the converted integer and a boolean indicating success.</returns>
        public static (int value, bool success) GetInteger(string input)
        {
            bool success = int.TryParse(input, out int result);
            return (result, success);
        }

        /// <summary>
        /// Attempts to convert a string to a double.
        /// </summary>
        public static (double value, bool success) GetDouble(string input)
        {
            bool success = double.TryParse(input, out double result);
            return (result, success);
        }
    }
}
