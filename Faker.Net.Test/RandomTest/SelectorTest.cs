using System;
using System.Collections.Generic;
using System.Reflection;
using Faker.Random;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Faker.Net.Test.RandomTest
{
    [TestClass]
    public class SelectorTest
    {
        [TestMethod]
        public void TestMultupleSelect()
        {
            // Test the even distribution
            const int iter = 10000000;
            const int sourceSize = 40;
            const int selectionSize = 5;
            const float accuracy = 0.01f;
            int[] source = new int[sourceSize];
            for (int i = 0; i < sourceSize; i++) source[i] = i;
            Dictionary<int, int> resultCount = new Dictionary<int, int>();
            for (int i = 0; i < sourceSize; i++) resultCount.Add(i, 0);
            for (int i = 0; i < iter; i++)
            {
                var selectorType = Type.GetType("Faker.Random.Selector, Faker.Net");
                var method = selectorType.GetMethod("GetMultipleRandomItemsFromList", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                var result = (IEnumerable<int>)method.Invoke(null, new object[] { source, selectionSize });
                foreach (var r in result) resultCount[r]++;
            }

            foreach(var kvp in resultCount)
            {
                Assert.IsTrue(Math.Abs(kvp.Value / (float)iter - (float)selectionSize / sourceSize) <= accuracy);
            }
        }
    }
}
