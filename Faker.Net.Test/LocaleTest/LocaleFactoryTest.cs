using Faker.Locales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Reflection;

namespace Faker.Net.Test.LocaleTest
{
    [TestClass]
    public class LocaleFactoryTest
    {
        [TestMethod]
        public void TestCreate()
        {
            var localeFactoryType = typeof(En).Assembly.GetType("Faker.Locales.LocaleFactory");
            var createMethod = localeFactoryType.GetMethod("Create", BindingFlags.Public | BindingFlags.Static);
            var result = createMethod.Invoke(null, new object[] { LocaleType.en });
            Assert.AreEqual(typeof(En), result.GetType());
        }
    }
}
