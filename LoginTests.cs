using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Security.Cryptography.X509Certificates;




namespace SoftwareTestingSelenium
{
    public class LoginTests
    { 
        private IWebDriver diver;

        [TestInitialize]
        public void Setup()
        {
            diver = new ChromeDriver();
           
        }

        [TestMethod]
        public void Login_with_Valid_Credentials_Should_Succeed()
        {
           diver.Navigate().GoToUrl("https://localhost:7048");

            diver.FindElement(By.Name("Username")).SendKeys("admin");
            diver.FindElement(By.Name("Password")).SendKeys("1234");
            diver.FindElement(By.TagName("button")).Click();

            Assert.IsTrue(
                diver.PageSource.Contains("Login erfolgreich")
            );       
            
        }

        [TestCleanup]

        public void Teardown()
        {

            diver.Quit();

        }

    }
}
