using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

class Program
{
    static void Main()
    {

        Console.Write("Digite seu login do GitHub: ");
        string login = Console.ReadLine()!;

        Console.Write("Digite sua senha: ");
        string password = Console.ReadLine()!;

        var driver = new ChromeDriver();

        driver.Url = "https://github.com/login";


        var email = driver.FindElement(By.Name("login"));
        email.Clear();
        email.SendKeys(login);

        var senha = driver.FindElement(By.Name("password"));
        senha.Clear();
        senha.SendKeys(password);

        driver.FindElement(By.Name("commit")).Click();
        driver.FindElement(By.XPath("/html/body/div[1]/div[2]/header/div[1]/div[2]/div[4]/deferred-side-panel/include-fragment/react-partial-anchor/button")).Click();
        driver.FindElement(By.XPath("//*[@id=\"__primerPortalRoot__\"]/div/div/div[2]/div/ul/li[4]")).Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.FindElements(By.CssSelector("h3.wb-break-all a")).Count > 0);

        var repoElements = driver.FindElements(By.CssSelector("h3.wb-break-all a"));
        foreach (var repo in repoElements)
        {
            string repoName = repo.Text.Trim();
            Console.WriteLine($"- {repoName}");
        }

        driver.Quit();
    }
}
