using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTests
{
    [TestClass]
    public class TestLoginAdditional
    {
        [TestMethod]
        public void TestCheckLoginWithInvalidCredentials()
        {
            var email = "invalid@example.com";
            var password = "wrongpassword";
            var accountsLogic = new AccountsLogic();

            var result = accountsLogic.CheckLogin(email, password);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void TestCheckLoginWithEmptyCredentials()
        {
            var email = "";
            var password = "";
            var accountsLogic = new AccountsLogic();

            var result = accountsLogic.CheckLogin(email, password);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void TestCheckLoginWithNullCredentials()
        {
            string email = null;
            string password = null;
            var accountsLogic = new AccountsLogic();

            var result = accountsLogic.CheckLogin(email, password);

            Assert.IsNull(result);
        }
    }
}