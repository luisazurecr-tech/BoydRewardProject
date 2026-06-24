using System;
using OpenQA.Selenium;

namespace BoydRewardAutomation.Pages
{
    public class LocationsPage
    {
        // POM: Mapeamento de Elementos (Infraestrutura Web-Only via inspeção de DOM)
        private readonly By drpRegionFilter = By.XPath("//select[@id='region-filter']");
        private readonly By btnSearchLocations = By.CssSelector("button.search-locations");
        private readonly By lblFirstResult = By.XPath("(//div[@class='location-card'])[1]");

        // Métodos de interação pendentes para a fase de execução local
        public void SelectRegion(string regionName)
        {
            // TODO: Implementar seleção via SelectElement quando o ambiente local for liberado pela Infosec
        }

        public void ClickSearch()
        {
            // TODO: Implementar IWebElement.Click()
        }
    }
}
