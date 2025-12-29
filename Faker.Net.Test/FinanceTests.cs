using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Faker.Locales;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Faker.Tests
{
    [TestClass]
    public class FinanceTests
    {
        [TestMethod]
        public void GetCurrencyCodeTest()
        {
            var key = Finance.Default.GetCurrencyName();
            var assembly = typeof(Finance).Assembly;
            var enType = assembly.GetTypes().FirstOrDefault(t => t.Name == "En" && t.Namespace != null && t.Namespace.StartsWith("Faker.Locales"));
            Assert.IsNotNull(enType, "En locale type not found in assembly");
            var enInstance = Activator.CreateInstance(enType);
            var currencyProperty = enType.GetProperty("Currency", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(currencyProperty, "Currency property not found on En type");
            var currencyDict = currencyProperty.GetValue(enInstance) as IDictionary<string, string>;
            Assert.IsNotNull(currencyDict, "Currency dictionary is null");
            Assert.IsTrue(currencyDict.Keys.Contains(key));
        }
    }
}
