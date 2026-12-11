using System;
using Lost.Shared.Entities;

namespace Lost.Shared.Helper;

public class GenericsHelper
{
    /// <summary>
    /// Converts a value to the requested type using the standard conversion rules.
    /// </summary>
    /// <param name="value">The value to convert using the standard conversion rules.</param>
    /// <typeparam name="T">The desired result type.</typeparam>
    /// <returns>The supplied value converted to T.</returns>
    public static T ConvertValue<T>(object value)
    {
        return (T)Convert.ChangeType(value, typeof(T));
    }

    /// <summary>
    /// Converts the saved jagged maze array into a rectangular grid and clears its visited flags.
    /// </summary>
    /// <param name="data">
    /// The saved maze rows, each with the same number of cells. Their visited flags are cleared.
    /// </param>
    /// <returns>A rectangular grid sharing the supplied cell objects, with visited flags cleared.</returns>
    public static MazeCell[,] GetMazeCellArray(MazeCell[][] data)
    {
        var width = data.Length;
        var height = data[0].Length;
        var x = new MazeCell[data.Length, data[0].Length];
        for (var i = 0; i < height; i++)
        {
            for (var j = 0; j < width; j++)
            {
                x[j, i] = data[j][i];
                x[j, i].IsVisited = false;
            }
        }
        return x;
    }
}
