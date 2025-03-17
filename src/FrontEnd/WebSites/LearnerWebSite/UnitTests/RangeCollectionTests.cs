using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Learning.Mlx.FrontEnd.Services.Implementations;

namespace Tests
{
    [TestClass]
    public class RangeCollectionTests
    {
        [TestMethod]
        public void RangeCollectionCoreTests()
        {
            RangeCollection rangeCollectionObj = new RangeCollection("", 10);
            Assert.IsTrue(rangeCollectionObj.ToString().Length == 0);

            rangeCollectionObj = new RangeCollection("0,0");
            Assert.IsTrue(rangeCollectionObj.ToString().Length == 0);

            rangeCollectionObj = new RangeCollection("0,1");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,1");

            rangeCollectionObj = new RangeCollection("0,14;2,8");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,14");


            rangeCollectionObj = new RangeCollection("0,14;2,6");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,14");


            rangeCollectionObj = new RangeCollection("0,1;2,3;4,5");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,1;2,3;4,5");

            rangeCollectionObj = new RangeCollection("2,3;4,5;0,1");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,1;2,3;4,5");

            rangeCollectionObj = new RangeCollection("0,1;1,2;2,3");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,3");

            rangeCollectionObj = new RangeCollection("0,1;1,2;2,3;4,5");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,3;4,5");

            rangeCollectionObj = new RangeCollection("0,1;0,2;1,3;4,5");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,3;4,5");

            rangeCollectionObj = new RangeCollection("0,1;1,2;0,3;4,5");
            Assert.IsTrue(rangeCollectionObj.ToString() == "0,3;4,5");
        }
    }
}
