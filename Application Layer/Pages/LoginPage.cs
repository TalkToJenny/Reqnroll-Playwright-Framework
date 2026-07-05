using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightBeginner.Application_Layer.Pages
{
    public class LoginPage
    {
        private IPage _page;
        private  ILocator _lnkLogin => _page.Locator(selector: "text=Login");
        private  ILocator _usernameTextField => _page.Locator(selector: "#UserName");
        private  ILocator _passwordTextField => _page.Locator(selector: "#Password");
        private  ILocator _signinBtn => _page.GetByRole(AriaRole.Button, new() { Name = "Sign In" });
        private  ILocator _lnkDetails; //not used because the details cannot be used as the sign that a login was successful
        private ILocator _employeeList => _page.GetByRole(AriaRole.Link, new() { Name = "👥 Employees" });
        private  ILocator _lnkLogout => _page.GetByRole(AriaRole.Button, new() { Name = "Logout" });
        public LoginPage(IPage page) => _page = page;
        /*  {
              _page = page;
              //_signinBtn = _page.Locator(selector: "text=Sign In");
              //_signinBtn = _page.GetByRole(AriaRole.Button, new() { Name = "Sign In" });
              //_lnkDetails = _page.Locator(selector: "text = 'Details'");
              //_lnkLogout = _page.Locator(selector: "text = 'Logout'");
          }*/

        public async Task ClickLogin()
        {
            await Task.WhenAll(
                _page.WaitForURLAsync("**/Login"),
                _lnkLogin.ClickAsync()
            );

        }
        public async Task Login(string username, string password)
        {
            await _usernameTextField.FillAsync(username);
            await _passwordTextField.FillAsync(password);
            await _signinBtn.ClickAsync();
        }

        public async Task ClickEmployeesList() => await _employeeList.ClickAsync();


        public async Task<bool> IsLogoutTabDisplayed() => await _lnkLogout.IsVisibleAsync();
        public async Task<bool> IsEmployeesDetailDisplayed() => await _employeeList.IsVisibleAsync();
        //assertion
        public async Task <string> GetLoginFailureMessage()
        {
            //return GetElementsText(LocateElement("//div[contains(@class,'alert-danger') and contains(.,'Incorrect login or password provided')]"));
           // await _page.PauseAsync();
            return await _page.GetByText("Invalid login attempt.", new() { Exact = true }).InnerTextAsync(); 
            //page.GetByText("Invalid login attempt.", new() { Exact = true })
        }
    }
}
