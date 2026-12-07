using System.ComponentModel.DataAnnotations;

namespace BPCalculator
{
    // BP categories
    // ReSharper disable once InconsistentNaming
    public enum BPCategory
    {
        [Display(Name="Low Blood Pressure")] Low,
        [Display(Name="Ideal Blood Pressure")]  Ideal,
        [Display(Name="Pre-High Blood Pressure")] PreHigh,
        [Display(Name ="High Blood Pressure")]  High
    }

    public class BloodPressure
    {
        private const int SystolicMin = 70;
        private const int SystolicMax = 190;
        private const int DiastolicMin = 40;
        private const int DiastolicMax = 100;

        [Range(SystolicMin, SystolicMax, ErrorMessage = "Invalid Systolic Value (Must be greater than {1} and less than {2})")]
        public int Systolic { get; set; }                       // mmHG

        [Range(DiastolicMin, DiastolicMax, ErrorMessage = "Invalid Diastolic Value (Must be greater than {1} and less than {2})")]
        public int Diastolic { get; set; }                      // mmHG

        // calculate BP category
        public BPCategory Category
        {
            get
            {
                var categ = Systolic switch
                {
                    < 90 when Diastolic < 60 => BPCategory.Low,
                    < 120 when Diastolic < 80 => BPCategory.Ideal,
                    < 140 when Diastolic < 90 => BPCategory.PreHigh,
                    _ => BPCategory.High
                };
                return categ;
            }
        }

        public void CalcReset()
        {
            Systolic = 0;
            Diastolic = 0;
        }
    }
}
