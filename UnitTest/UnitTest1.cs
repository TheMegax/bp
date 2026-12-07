using BPCalculator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTest;

[TestClass]
public class Tests
{
    [DataTestMethod]
    [DataRow(60,30, BPCategory.Low)]
    [DataRow(-10, -10, BPCategory.Low)]
    [DataRow(100, 60, BPCategory.Ideal)]
    [DataRow(100, 70, BPCategory.Ideal)]
    [DataRow(120, 80, BPCategory.PreHigh)]
    [DataRow(130, 85, BPCategory.PreHigh)]
    [DataRow(140, 90, BPCategory.High)]
    [DataRow(190, 90, BPCategory.High)]
    [DataRow(230, 100, BPCategory.High)]
    [DataRow(230, 0, BPCategory.High)]
    [DataRow(90, 85, BPCategory.PreHigh)]
    [DataRow(85, 85, BPCategory.PreHigh)]
    // ReSharper disable once InconsistentNaming
    public void TestBPCategories(int systolic, int diastolic, BPCategory cat)
    {
        // ReSharper disable once UseObjectOrCollectionInitializer
        var bp = new BloodPressure();
        bp.Systolic = systolic;
        bp.Diastolic = diastolic;
        Console.Out.WriteLine($"systolic: {systolic.ToString()}, " +
                              $"diastolic: {diastolic.ToString()}, " +
                              $"category: {cat.ToString()})");
        Assert.AreEqual(cat, bp.Category);
    }
}
