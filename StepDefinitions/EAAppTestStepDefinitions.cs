using System;
using FluentAssertions;
using NUnit.Framework;
using PlaywrightBeginner.Application_Layer.Pages;
using Reqnroll;
using Reqnroll.Assist.Dynamic;
using ReqnrollPlaywrightBDD.Drivers;

namespace ReqnrollPlaywrightBDD.StepDefinitions
{
    [Binding]
    public class EAAppTestStepDefinitions
    {
       // ScenarioContext _scenarioContext;
        private  Driver _driver;
        private LoginPage _loginPage;
        public EAAppTestStepDefinitions(Driver driver) //introducing the driver class into our test
        {
            _driver = driver;
            _loginPage = new LoginPage(_driver.Page);
        }
        /*public EAAppTestStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }*/
        [Given("I navigate to application")]
        public void GivenINavigateToApplication()
        {
            _driver.Page.GotoAsync(url: "http://www.eaapp.somee.com");
        }

        [Given("I click login link")]
        public async Task GivenIClickLoginLink()
        {
            await _loginPage.ClickLogin();
        }

        [Given("I enter the following login details")]
        public async Task GivenIEnterTheFollowingDetails(DataTable dataTable)
        { //remember to download reqnroll.assist.dynamic to read from a table
            dynamic credential = dataTable.CreateDynamicInstance();
            await _loginPage.Login(Convert.ToString(credential.UserName),
                                                       Convert.ToString(credential.Password));
        }
        [Then("User should be shown the error message {string}")]
        public async Task ThenUserShouldBeShownTheErrorMessage(string expectedErrorMessage)
        {
            var actualErrorMessage = await _loginPage.GetLoginFailureMessage();
            actualErrorMessage.Should().Be(expectedErrorMessage);
        }


        [Then("I see the logout button")]
        public async Task ThenISeeTheLogoutButton()
        {
            
            var isExist = await _loginPage.IsLogoutTabDisplayed();
            //Assert.IsTrue(isExist);
            isExist.Should().Be(true);
        }

    }
}
