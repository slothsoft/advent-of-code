using System.IO;
using NUnit.Framework;

namespace AoC.day1;

public class DustyShedTest {
    [Test]
    public void Example1() {
        var example = new DustyShed(File.ReadAllLines(@"01\example.txt"));
        
        Assert.AreEqual(186276,  example.Calculate1());       
    }

    [Test]
    public void Puzzle1() {
        var puzzle = new DustyShed(File.ReadAllLines(@"01\input.txt"));
        
        Assert.AreEqual(392977760,  puzzle.Calculate1());  
    }

    [Test]
    public void Example2() {
        var example = new DustyShed(File.ReadAllLines(@"01\example.txt"));
        
        Assert.AreEqual(193050,  example.Calculate2());   
    }

    [Test]
    public void Puzzle2() {
        var puzzle = new DustyShed(File.ReadAllLines(@"01\input.txt"));
        
        Assert.AreEqual(93999312,  puzzle.Calculate2());  
    }
}
