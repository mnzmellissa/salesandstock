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
            _document = XDocument.Load(@"Resources\Sales_Stock_Test.xml");
        }

        [Test]
        public void WhenGetProductsShouldReturnProducts()
        {
            var products = _reportHelper.GetProducts(_document).ToList();

            var mouse = products.ElementAt(0);
            Assert.That(mouse?.Element("Name")?.Value ?? "", Is.EqualTo("Mouse"));
            Assert.That(int.Parse(mouse?.Element("SalesInformation")?.Element("InStockQuantity")?.Value ?? "0"), Is.EqualTo(2));

            var pendrive = products.ElementAt(1);
            Assert.That(pendrive?.Element("Name")?.Value ?? "", Is.EqualTo("PenDrive 64gb"));
            Assert.That(int.Parse(pendrive?.Element("SalesInformation")?.Element("InStockQuantity")?.Value ?? "0"), Is.EqualTo(0));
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