class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(Exchange(Currency.Usd, 2));
    }

    static double Exchange(Enum currency, double azn)
    {
        if (currency.GetType() != typeof(Currency))
        {
            return 0;
        }

        switch ((Currency)currency)
        {
            case Currency.Usd:
                return azn * 0.59;

            case Currency.Eur:
                return azn * 0.51;

            case Currency.Try:
                return azn * 26.5;

            default:
                return 0;
        }
    }
}