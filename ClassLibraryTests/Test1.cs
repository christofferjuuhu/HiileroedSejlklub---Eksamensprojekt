using ClassLibrary.Models;

namespace ClassLibraryTests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Boat b = new Boat();
            Assert.IsNotNull(b);
        }
    }
}
