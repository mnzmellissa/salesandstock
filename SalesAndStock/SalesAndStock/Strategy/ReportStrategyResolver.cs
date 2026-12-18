namespace SalesAndStock.Strategy
{
    internal class ReportStrategyResolver
    {
        public IReport Resolve(MenuOption option)
        {
            if (option == MenuOption.QuantityProductsInStock)
                return new ReportProductsStock();

            if (option == MenuOption.TotalSalesValueProductsStock)
                return new ReportTotalSaleValue();

            return new ReportInvalidOption();
        }
    }
}
