using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace UnitTests
{
    [TestClass]
    public class SignUpCheckerTest
    {
        private readonly SignUpChecker _signUpChecker;
        public SignUpCheckerTest()
        {
            _signUpChecker = new SignUpChecker();
        }
        [TestMethod]
        public void PasswordRules_ValidPassword_ReturnsPassword()
        {
            string validPassword = "Valid1@Password";
            string result = _signUpChecker.PasswordRules(() => validPassword);
            Assert.AreEqual(validPassword, result);
        }

        [TestMethod]
        public void ValidateEmail_ValidEmail_ReturnsEmail()
        {
            string validEmail = "test@example.com";
            string result = _signUpChecker.ValidateEmail(() => validEmail);
            Assert.AreEqual(validEmail, result);
        }


        [TestMethod]
        public void PhoneNumberRules_ValidPhoneNumber11Long_ReturnsPhoneNumber()
        {
            string validPhoneNumber = "+12345678901";
            string result = _signUpChecker.PhoneNumberRules(() => validPhoneNumber);
            Assert.AreEqual(validPhoneNumber, result);
        }

        [TestMethod]
        public void EditPhoneNumber_ValidPhoneNumber10Long_ReturnsPhoneNumber()
        {
            string validPhoneNumber = "+9876543210";
            string result = _signUpChecker.EditPhoneNumber(() => validPhoneNumber);
            Assert.AreEqual(validPhoneNumber, result);
        }

        [TestMethod]
        public void EditPhoneNumber_ValidPhoneNumber15Long_ReturnsPhoneNumber()
        {
            string validPhoneNumber = "012345678912345";
            string result = _signUpChecker.EditPhoneNumber(() => validPhoneNumber);
            Assert.AreEqual(validPhoneNumber, result);
        }

        [TestMethod]
        public void ValidateDate_ValidDate_ReturnsDate()
        {
            string validDate = "01-01-2000";
            string result = _signUpChecker.ValidateDate(() => validDate);
            Assert.AreEqual(validDate, result);
        }

        [TestMethod]
        public void ValidateName_ValidName_ReturnsName()
        {
            string validName = "John Doe";
            string result = _signUpChecker.ValidateName(() => validName);
            Assert.AreEqual(validName, result);
        }

        [TestMethod]
        public void ValidateAddress_ValidAddress_ReturnsAddress()
        {
            string validAddress = "123 Main St";
            string result = _signUpChecker.ValidateAddress(() => validAddress);
            Assert.AreEqual(validAddress, result);
        }
    }
}