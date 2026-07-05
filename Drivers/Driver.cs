using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqnrollPlaywrightBDD.Drivers
{
    public class Driver :IDisposable
    { //in order to close the browser after it has been called, we inherit IDisposable of the c sharp class, with red line, choose the first on show fixes to implement a  missing method
        private Task<IPage> _page;
        private IBrowser? _browser;
        public Driver()
        {
            _page = InitialisePlaywright();
            //reduced lines of code using lambda expression as seen below
        }
        // public Driver() => _page = InitialisePlaywright();

        //in order to have access to the page property from out test code where we could be able to perfomr some actions such as navigating to the url etc
        //we need to create a property as shown below, type 'prop then space', the edit it from Ipage Page =>.....
        public IPage Page => _page.Result; //we use result because its a Task and in order to resolve the task, we need to use the result property

        public void Dispose()
        {
            //import the private IBrowser as aglobal variable, even if its null, it doesnt close it directly
            _browser?.CloseAsync();
            //the line of code is reduced using lambda expression as seen below
        }
        //public void Dispose() => _browser?.CloseAsync();

        public async Task<IPage> InitialisePlaywright()
        {
            var playwright = await Playwright.CreateAsync();
            //await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            _browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
            });
            //return await browser.NewPageAsync();
            return await _browser.NewPageAsync();
            
        }
    
}
}
