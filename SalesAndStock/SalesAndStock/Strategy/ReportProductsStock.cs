using System.Xml.Linq;

namespace SalesAndStock.Strategy
{
    public class ReportProductsStock : IReport
    {
        public void Print(TextWriter writer)
        {
            var document = ReadSalesAndStockXml();
            var distinctProducts = GetProducts(document);
            const int nameColumnSize = -30;

            writer.WriteLine($"\n{"Name",-nameColumnSize}Quantity");

            foreach (var product in distinctProducts)
            {
                if (product == null)
                    continue;

                string name = product.Element("Name")?.Value ?? "";
                int stockQuantity =
                    int.Parse(
                        product.Element("SalesInformation")?.Element("InStockQuantity")?.Value ?? "0");

                writer.WriteLine($"{name,-nameColumnSize}{stockQuantity}");
            }
        }

        public IEnumerable<XElement?> GetProducts(XDocument document)
        {
            var products = document.Descendants("Product");
            var distinctProducts = products.GroupBy(x => x.Attribute("id")?.Value).Select(group => group.MaxBy(x => x.Element("ModificationDate")?.Value));
            return distinctProducts;
        }

        private XDocument ReadSalesAndStockXml()
        {
            var filePath = Path.GetFullPath("Sales_Stock.xml");
            var document = XDocument.Load(filePath);
            return document;
        }
    }
}
