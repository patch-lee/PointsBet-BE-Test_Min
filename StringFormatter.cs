using System.Text;

namespace PointsBet_Backend_Online_Code_Test
{

    /*
    Improve a block of code as you see fit in C#.
    You may make any improvements you see fit, for example:
      - Cleaning up code
      - Removing redundancy
      - Refactoring / simplifying
      - Fixing typos
      - Any other light-weight optimisation
    */
    public class StringFormatter
    {

        //Code to improve
        public static string ToCommaSeparatedList(string[] words, string quote)
        {
            // Can progress 0 length
            if (words == null)
            {
                throw new ArgumentException("Words cannot be null", nameof(words));
            }

            // Need to check with business, if empty string is acceptable (e.g. "") since this still works even the value is null.
            // if (String.IsNullOrEmpty(value))
            // {
            //     throw new ArgumentException("Quote cannot be null or empty", nameof(quote));
            // }

            // Use StringBuilder for better performance, memory usage, and long string concatenation.
            StringBuilder sBuilder = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                string value = words[i];

                // Assuming can accept null or empty, need to check with business.
                // if (String.IsNullOrEmpty(value))
                // {
                //     continue;
                // }

                // Add formatted value
                sBuilder.AppendFormat("{0}{1}{0}", quote, value);

                // If not last, add comma
                if (i < words.Length - 1)
                {
                    sBuilder.Append(", ");
                }
            }

            return sBuilder.ToString();
        }
    }
}
