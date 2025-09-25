using Microsoft.VisualStudio.CodeCoverage;

namespace TestProject1
{
    [TestClass]
    public class OperationsTests
    {
        [TestMethod]
        public void SumEvenEmpty()
        {
            int[] a = new int[0];
            int[] b = new int[0];

            int[] sumeven = Operations.PlusElem(a, b);
            Assert.AreEqual(0, sumeven.Length);
        }
        [TestMethod]
        public void SumEvenNoEven()
        {
            int[] a = {1, 3, 7};
            int[] b = {9, 11, 3 };

            int[] sumeven = Operations.PlusElem(a, b);
            Assert.AreEqual(0, sumeven.Length);
        }
        [TestMethod]
        public void SumEvenCol()
        {
            int[] a = { 2, 3, 4 };
            int[] b = { 6, 7, 8 };
            int[] exepted = { 8, 12 };

            int[] sumeven = Operations.PlusElem(a, b);
            CollectionAssert.AreEqual(exepted, sumeven);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void SumEvenDifLength()
        {
            int[] a = { 1, 3, 7 };
            int[] b = { 9, 11};

            Operations.PlusElem(a, b);
        }
        [TestMethod]
        public void ShiftArr()
        {
            double[] array = [0];
            double[] shift = [0];

            Operations.ShiftLeft(array, 2);
            CollectionAssert.AreEqual(array, shift);
        }
        [TestMethod]
        public void ShiftLeftZero()
        {
            double[] array = {1.0, 2.3, 4.6};
            double[] shift = {1.0, 2.3, 4.6};

            Operations.ShiftLeft(array, 0);
            CollectionAssert.AreEqual(array, shift);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void ShiftLeftExp()
        {
            double[]? array = null;

            Operations.ShiftLeft(array, 4);
        }
        [TestMethod]
        public void FindSubIndexPos()
        {
            int[] seq = { 1, 2};
            int[] vec = { 1, 2, 3, 3, 2, 3 };

            int index = Operations.Find(seq, vec);
            Assert.AreEqual(0, index);
        }
        [TestMethod]
        public void FindSubIndexTr()
        {
            int[] seq = { 3, 3 };
            int[] vec = { 1, 2, 3, 3, 2, 3 };

            int index = Operations.Find(seq, vec);
            Assert.AreEqual(2, index);
        }
        [TestMethod]
        public void FindSubIndexNF()
        {
            int[] seq = { 3, 5 };
            int[] vec = { 1, 2, 3, 3, 2, 3 };

            int index = Operations.Find(seq, vec);
            Assert.AreEqual(-1, index);
        }
    }
}
