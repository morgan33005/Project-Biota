public class female : sex
{
    public int litterSize;
    public double birthRentention;
    public double spermRention;
    public reproduction reproductionMethod;

    public void giveBirth() => reproductionMethod.giveBirth();
}