namespace SalesAndStock.Strategy
{
    internal class ReportInvalidOption : IReport
    {
        public void Print(TextWriter textWriter)
        {
            textWriter.WriteLine("Invalid option");
        }
    }
}
