using System.Collections.Generic;

namespace prove_01;

public class Lists
{
    /// <summary>
    /// This function will produce a list of size 'length' starting with 'number' followed by multiples of 'number'. For
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}. Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // Create an array with the requested number of multiples.
        double[] multiples = new double[length];

        // Fill the array with number, 2 * number, 3 * number, and so on.
        for (int i = 0; i < length; i++)
        {
            multiples[i] = number * (i + 1);
        }

        return multiples;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'. For example, if the data is
    /// <c>&lt;List&gt;{1, 2, 3, 4, 5, 6, 7, 8, 9}</c> and an amount is 3 then the list returned should be
    /// <c>&lt;List&gt;{7, 8, 9, 1, 2, 3, 4, 5, 6}</c>. The value of amount will be in the range of <c>1</c> and
    /// <c>data.Count</c>.
    ///
    /// Because a list is dynamic, this function will modify the existing <c>data</c> list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // Find the index where the last 'amount' values begin.
        int splitIndex = data.Count - amount;

        // Save the last 'amount' values before removing them from the original list.
        List<int> valuesToMove = data.GetRange(splitIndex, amount);

        // Remove those values from the end of the original list.
        data.RemoveRange(splitIndex, amount);

        // Insert the saved values at the beginning to rotate the list right.
        data.InsertRange(0, valuesToMove);
    }
}
