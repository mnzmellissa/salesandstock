using System.Xml.Linq;

namespace SalesAndStock.UnitTests
{
    public class ReportHelperTests
    {
        private ReportHelper _reportHelper;
        private XDocument _document;
        
        [SetUp]
        public void Setup()
        {
            _reportHelper = new ReportHelper();
            _document = XDocument.Load(@"Resources\Sales_Stock.xml");
        }

        [Test]
        public void WhenGetProductsShouldReturnProducts()
        {
            var products = _reportHelper.GetProducts(_document).ToList();
            Assert.That(products.ElementAt(0)?.Element("Name")?.Value ?? "", Is.EqualTo("Mouse"));
            Assert.That(int.Parse(products.ElementAt(0)?.Element("SalesInformation")?.Element("InStockQuantity")?.Value ?? "0"), Is.EqualTo(2));

            Assert.That(products.ElementAt(1)?.Element("Name")?.Value ?? "", Is.EqualTo("PenDrive 64gb"));
            Assert.That(int.Parse(products.ElementAt(1)?.Element("SalesInformation")?.Element("InStockQuantity")?.Value ?? "0"), Is.EqualTo(0));
        }

        [Test]
        public void WhenPrintProductsInStockShouldPickUpMostRecentProducts()
        {
            var products = _reportHelper.GetProducts(_document);

            var mouse = products.First(x =>
                x?.Element("Name")?.Value == "Mouse");

            Assert.That(
                int.Parse(
                    mouse?.Element("SalesInformation")?
                        .Element("InStockQuantity")?
                        .Value ?? "0"),
                Is.EqualTo(2));
        }

        [Test]
        public void WhenPrintProductsInStockShouldPrintTitle()
        {
            Assert.Fail("In development...");
        }

        [Test]
        public void WhenPrintProductsInStockShouldPrintProductsData()
        {
            Assert.Fail("In development...");
        }
    }
}