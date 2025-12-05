using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Reflection;

namespace Faker.Net.Test.LocaleTest
{
    [TestClass]
    public class En
    {
        [TestMethod]
        public void TestCurrencyRead()
        {
            var assembly = Assembly.Load("Faker.Net");
            var enType = assembly.GetType("Faker.Locales.En");
            var en = Activator.CreateInstance(enType);
            var currencyProperty = enType.GetProperty("Currency");
            var dic = currencyProperty.GetValue(en);
            var dicType = dic.GetType();
            var indexer = dicType.GetProperty("Item");
            dynamic result = indexer.GetValue(dic, new object[] { "UAE Dirham" });
            Assert.AreEqual("AED", result["code"]);
        }
    }
}
