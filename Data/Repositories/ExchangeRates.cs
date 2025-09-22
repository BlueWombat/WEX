using System.Net;
using Data.Models;
using Newtonsoft.Json;

namespace Data.Repositories
{
    public static class ExchangeRates
    {
        private static ExchangeRate[] Read(bool useLiveData)
        {
            string exchangeRatesFile;

            if (useLiveData)
            {
                var client = new WebClient();
                exchangeRatesFile = client.DownloadString("https://api.fiscaldata.treasury.gov/services/api/fiscal_service/v1/accounting/od/rates_of_exchange?fields=record_date,effective_date,country_currency_desc,exchange_rate&page[number]=1&page[size]=1000000000");
            }
            else
            {
                var exchangeRatesPath = Path.Combine(Environment.CurrentDirectory, "data", "RprtRateXchgCln_20010331_20250630.json");
                exchangeRatesFile = File.ReadAllText(exchangeRatesPath);
            }
            var anonType = new { data = Array.Empty<ExchangeRate>() };
            var exchangeRatesJson = JsonConvert.DeserializeAnonymousType(exchangeRatesFile, anonType);
            return exchangeRatesJson.data;
        }

        public static ExchangeRate[] GetRates(bool useLiveData)
        {
            return GetRates(null, useLiveData);
        }

        public static ExchangeRate[] GetRates(string? countryCurrency, bool useLiveData)
        {
            if (countryCurrency == null)
                return Read(useLiveData);
            return Read(useLiveData).Where(x => x.country_currency_desc.Equals(countryCurrency, StringComparison.OrdinalIgnoreCase)).ToArray();
        }
    }
}
