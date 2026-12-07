using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Lab3_KPI
{
    [TestFixture]
    public class Variant3Tests
    {
        private IWebDriver driver;
        private const string BaseUrl = "https://the-internet.herokuapp.com";

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }

        // 1. Checkboxes
        [Test]
        public void Test1_Checkboxes()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/checkboxes");
            var checkboxes = driver.FindElements(By.CssSelector("#checkboxes input[type='checkbox']"));
            Assert.That(checkboxes.Count, Is.EqualTo(2), "Має бути 2 чекбокси");
            Assert.That(checkboxes[0].Selected, Is.False);
            Assert.That(checkboxes[1].Selected, Is.True);

            // Act
            checkboxes[0].Click();
            checkboxes[1].Click();

            // Assert
            Assert.That(checkboxes[0].Selected, Is.True);
            Assert.That(checkboxes[1].Selected, Is.False);
        }

        // 2. Add/Remove Elements
        [Test]
        public void Test2_AddRemoveElements()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/add_remove_elements/");
            var addButton = driver.FindElement(By.XPath("//button[text()='Add Element']"));

            // Act
            addButton.Click();
            addButton.Click();
            addButton.Click();
            var deleteButtons = driver.FindElements(By.ClassName("added-manually"));
            Assert.That(deleteButtons.Count, Is.EqualTo(3), "Має з'явитися 3 кнопки Delete");

            deleteButtons[0].Click();

            // Assert
            deleteButtons = driver.FindElements(By.ClassName("added-manually"));
            Assert.That(deleteButtons.Count, Is.EqualTo(2), "Має залишитися 2 кнопки Delete");
        }

        // 3. Dropdown
        [Test]
        public void Test3_Dropdown()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");
            var dropdownElement = driver.FindElement(By.Id("dropdown"));
            var select = new SelectElement(dropdownElement);

            // Act & Assert (Option 1)
            select.SelectByText("Option 1");
            Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 1"));

            // Act & Assert (Option 2)
            select.SelectByValue("2");
            Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 2"));
        }

        // 4. Inputs
        [Test]
        public void Test4_Inputs()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/inputs");
            var inputField = driver.FindElement(By.TagName("input"));

            // Act
            inputField.SendKeys("12345");
            inputField.SendKeys(Keys.ArrowUp);

            // Assert
            Assert.That(inputField.GetAttribute("value"), Is.EqualTo("12346"));
        }

        // 5. Status Codes
        [Test]
        public void Test5_StatusCodes()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/status_codes");

            // Act
            driver.FindElement(By.LinkText("404")).Click();

            // Assert
            var contentText = driver.FindElement(By.CssSelector(".example p")).Text;
            Assert.That(contentText, Does.Contain("This page returned a 404 status code."));
        }

        // 6. Nested Frames
        [Test]
        public void Test6_NestedFrames()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/nested_frames");

            // Act (перехід у середній фрейм)
            driver.SwitchTo().Frame("frame-top");
            driver.SwitchTo().Frame("frame-middle");
            var middleText = driver.FindElement(By.Id("content")).Text;

            // Act (повернення і перехід у нижній фрейм)
            driver.SwitchTo().DefaultContent();
            driver.SwitchTo().Frame("frame-bottom");
            var bottomText = driver.FindElement(By.TagName("body")).Text;

            // Assert
            Assert.That(middleText, Is.EqualTo("MIDDLE"));
            Assert.That(bottomText, Does.Contain("BOTTOM"));
        }

        // 7. Form Authentication
        [Test]
        public void Test7_FormAuthentication()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/login");

            // Act (вхід)
            driver.FindElement(By.Id("username")).SendKeys("tomsmith");
            driver.FindElement(By.Id("password")).SendKeys("SuperSecretPassword!");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Assert (перевірка входу)
            var flashMessage = driver.FindElement(By.Id("flash")).Text;
            Assert.That(flashMessage, Does.Contain("You logged into a secure area!"));

            // Act (вихід)
            driver.FindElement(By.CssSelector("a.button.secondary.radius")).Click();

            // Assert (перевірка виходу)
            Assert.That(driver.Url, Does.Contain("/login"));
        }

        // 8. Dynamic Content
        [Test]
        public void Test8_DynamicContent()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_content");
            var paragraphsBefore = driver.FindElements(By.CssSelector("#content .row .large-10"))
                                         .Select(el => el.Text)
                                         .ToList();

            // Act
            driver.Navigate().Refresh();
            var paragraphsAfter = driver.FindElements(By.CssSelector("#content .row .large-10"))
                                        .Select(el => el.Text)
                                        .ToList();

            // Assert
            Assert.That(paragraphsAfter.Count, Is.GreaterThan(0));
            Assert.That(paragraphsAfter, Is.Not.EqualTo(paragraphsBefore), "Динамічний текст має змінитися після оновлення");
        }

        // 9. Disappearing Elements
        [Test]
        public void Test9_DisappearingElements()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/disappearing_elements");

            // Act
            var menuItems = driver.FindElements(By.CssSelector("ul li a"));

            // Assert
            Assert.That(menuItems.Count, Is.InRange(4, 5), "Кількість елементів меню має бути 4 або 5");
            Assert.That(menuItems[0].Text, Is.EqualTo("Home"));
        }

        // 10. Hover
        [Test]
        public void Test10_Hovers()
        {
            // Arrange
            driver.Navigate().GoToUrl($"{BaseUrl}/hovers");
            var avatars = driver.FindElements(By.ClassName("figure"));
            var captions = driver.FindElements(By.ClassName("figcaption"));
            Assert.That(captions[0].Displayed, Is.False);

            // Act
            Actions actions = new Actions(driver);
            actions.MoveToElement(avatars[0]).Perform();

            // Assert
            Assert.That(captions[0].Displayed, Is.True);
            Assert.That(captions[0].Text, Does.Contain("name: user1"));
        }
    }
}