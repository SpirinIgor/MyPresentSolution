using ClassLibraryPresent;

namespace TestProjectPresent
{
    [TestClass]
    public sealed class TestMyLibClass
    {
        [TestMethod]
        public void TestAdd()
        {
            int a = 5;
            int b = 2;

            int res = Calculate.Add(a, b);

            Assert.AreEqual(7, res);
        }

    }
}
