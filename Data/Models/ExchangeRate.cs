namespace Data.Models
{
    public class ExchangeRate
    {
#pragma warning disable IDE1006 // Naming Styles
        public DateTime record_date { get; set; }
        public string country_currency_desc { get; set; }
        public decimal exchange_rate { get; set; }
        public DateTime effective_date { get; set; }
#pragma warning restore IDE1006 // Naming Styles
    }
}
