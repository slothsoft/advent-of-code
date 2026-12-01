using System.Collections.Generic;
using System.Linq;

namespace AoC.day1;

/// <summary>
/// <a href="https://adventofcode.com/2026/day/1">Day 1: Dusty Shed</a>
/// </summary>
public class DustyShed {
    public DustyShed(IEnumerable<string> input) {
        Input = ParseInput(input);
    }

    internal int[] Input { get; }

    internal static int[] ParseInput(IEnumerable<string> input) {
        return input.Select(int.Parse).ToArray();
    }

    public long Calculate1() {
        return Product(Input.GroupBy(i => i).OrderByDescending(g => g.Count()).Take(3).Select(g => g.Key).ToArray());
    }

    private static long Product(int[] array) {
        var result = 1L;
        foreach (var t in array)
        {
            result *= t;
        }

        return result;
    }
    
    public long Calculate2() {
        return Product(Input.GroupBy(i => i).OrderBy(g => g.Count()).Take(3).Select(g => g.Key).ToArray());
    }

}