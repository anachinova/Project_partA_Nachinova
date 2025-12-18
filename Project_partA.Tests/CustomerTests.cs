using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project_partA_Nachinova;
using Project_partA_Nachinova.Models;

namespace Project_partA.Tests
{
    [TestClass]
    public class CustomerTests
    {
        [TestMethod]
        public void Customer_Created_WithValidData()
        {
            var customer = new Customer(1, "Oleh", "oleh@mail.com");

            Assert.AreEqual(1, customer.Id);
            Assert.AreEqual("Oleh", customer.FullName);
            Assert.AreEqual("oleh@mail.com", customer.Email);
        }
    }
}
