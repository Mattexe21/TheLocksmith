namespace TheLocksmith.Models;

public class TheLocksmithConfig
{
    public int BoxCellsH { get; set; } = 7;
    public int BoxCellsV { get; set; } = 9;
    public double KeyPriceMultiplier { get; set; } = 1.5;
    public double BoxPriceMultiplier { get; set; } = 1.15;
    /// <summary>Show The Locksmith in the insurance screen. Requested by users; set false to hide him there.</summary>
    public bool EnableInsurance { get; set; } = true;
}
