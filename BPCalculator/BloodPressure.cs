using System.ComponentModel.DataAnnotations;

namespace BPCalculator
{
    // BP categories
    public enum BPCategory
    {
        [Display(Name="Low Blood Pressure")] Low,
        [Display(Name="Ideal Blood Pressure")]  Ideal,
        [Display(Name="Pre-High Blood Pressure")] PreHigh,
        [Display(Name ="High Blood Pressure")]  High,
        [Display(Name = "Error")]  Error
    }

    public class BloodPressure
    {
        public const int SystolicMin = 70;
        public const int SystolicMax = 190;
        public const int DiastolicMin = 40;
        public const int DiastolicMax = 100;

        [Range(SystolicMin, SystolicMax, ErrorMessage = "Invalid Systolic Value (Must be greater than {1} and less than {2})")]
        public int Systolic { get; set; }                       // mmHG

        [Range(DiastolicMin, DiastolicMax, ErrorMessage = "Invalid Diastolic Value (Must be greater than {1} and less than {2})")]
        public int Diastolic { get; set; }                      // mmHG

        // calculate BP category
        public BPCategory Category
        {
            get
            {
                BPCategory categ;
                if (Systolic < 90 || Diastolic < 60)
                {
                    categ = BPCategory.Low;
                }
                else if (Systolic < 120 && Diastolic < 80)
                {
                    categ = BPCategory.Ideal;
                }
                else if (Systolic < 140 || Diastolic < 90)
                {
                    categ = BPCategory.PreHigh;
                }
                else if (Systolic >= 140 || Diastolic >= 90)
                {
                    categ = BPCategory.High;
                }
                else
                {
                    // Shouldn't happen!
                    categ = BPCategory.Error;
                }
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
