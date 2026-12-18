namespace SalesAndStock.Strategy
{
    internal class ReportTotalSaleValue:IReport
    {
        public void Print(TextWriter textWriter)
        {
            textWriter.WriteLine("Total sales value of products in stock report");
        }
    }
}
