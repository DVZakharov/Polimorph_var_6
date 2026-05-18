namespace Polimorph_var_6
{
    public interface IExchangeable
    {
        decimal ExchangeToRub();
        long ToExchangable();
        string Name { get; }
        string SubUnitName { get; }
    }


    /// <summary>
    /// абстрактный класс валюты
    /// </summary>
    /// <param name="amount">Количество деняг</param>
    /// <param name="exchangeratetorub">коэффициент пересчета в рубли (1 ко скольки)</param>
    public abstract class Currency(decimal amount, decimal exchangeratetorub) : IExchangeable
    {
        public decimal Amount { get; protected set; } = amount;
        public decimal ExchangeRateToRub { get; protected set; } = exchangeratetorub;
        public abstract string Name { get; }
        public abstract string SubUnitName { get; }

        public virtual decimal ExchangeToRub() => Amount * ExchangeRateToRub;
        public virtual long ToExchangable() => (long)(Amount * 100);
        public virtual void Print() => Console.Write($"{Amount} ");
    }

    /// <summary>
    /// Dollar
    /// </summary>
    /// <param name="amount">количество долларов с центами</param>
    /// <param name="exchangeratetorub">коэффициент пересчета в рубли (1 ко скольки)</param>
    public sealed class Dollar(decimal amount, decimal exchangeratetorub) : Currency(amount, exchangeratetorub)
    {
        public override string Name => "USD";
        public override string SubUnitName => "цент";
        public override void Print() => Console.Write($"{(int)Amount} долларов и {Math.Abs((int)((Amount - Math.Truncate(Amount)) * 100))} центов ");
    }

    /// <summary>
    /// Euro
    /// </summary>
    /// <param name="amount">количество евро с центами</param>
    /// <param name="exchangeratetorub">коэффициент пересчета в рубли (1 ко скольки)</param>
    public sealed class Euro(decimal amount, decimal exchangeratetorub) : Currency(amount, exchangeratetorub)
    {
        public override string Name => "EUR";
        public override string SubUnitName => "цент";
        public override void Print() => Console.Write($"{(int)Amount} евро и {Math.Abs((int)((Amount - Math.Truncate(Amount)) * 100))} центов ");
    }

    /// <summary>
    /// Pound
    /// </summary>
    /// <param name="amount">количество фунтов стерлинга с пенсами</param>
    /// <param name="exchangeratetorub">коэффициент пересчета в рубли (1 ко скольки)</param>
    public sealed class Pound(decimal amount, decimal exchangeratetorub) : Currency(amount, exchangeratetorub)
    {
        public override string Name => "GBP";
        public override string SubUnitName => "пенс";
        public override void Print() => Console.Write($"{(int)Amount} фунт и {Math.Abs((int)((Amount - Math.Truncate(Amount)) * 100))} пенс ");
    }

    public sealed class Purse
    {
        private readonly List<Currency> _currencies = [];

        public void Add(Currency currency) => _currencies.Add(currency);
        public decimal TotalInRub() => _currencies.Sum(x => Math.Round(x.ExchangeToRub(), 2));
        public void PrintContents()
        {
            Console.WriteLine("=== Содержимое кошелька ===");
            _currencies.ForEach(x => {
                Console.WriteLine($"Название валюты: {x.Name}");
                Console.Write($"- количество: ");
                x.Print();
                Console.WriteLine($"или {x.ToExchangable()} {x.SubUnitName}");
                Console.WriteLine($"- текущий курс: {x.ExchangeRateToRub}");
            });
            Console.WriteLine("---------------------------");
            Console.WriteLine($"ИТОГО: {TotalInRub()} RUB");
        }
    }

    class Program
    {
        static void Main()
        {
            decimal usdRate = 92.50m;
            decimal eurRate = 101.30m;
            decimal gbpRate = 117.80m;

            Purse myPurse = new();
            Console.WriteLine("========== Программа для работы с кошельком ============");
            while (true)
            {

                Console.WriteLine("Выберите что хотите сделать:\n" +
                    "1. Посмотреть курс\n" +
                    "2. Изменить курс доллара\n" +
                    "3. Изменить курс евро\n" +
                    "4. Изменить курс фунт стерлинга\n" +
                    "5. Добавить в кошелек доллары\n" +
                    "6. Добавить в кошелек евро\n" +
                    "7. Добавить в кошелек фунты стерлинга\n" +
                    "8. Вывести счёт кошелька в рублях\n" +
                    "9. Вывести содержимое кошелька\n" +
                    "Для завершения работы нажмите на любую кнопку кроме представленных...");

                string choice = Console.ReadLine();
                if (!int.TryParse(choice, out int parsed) || parsed < 1 || parsed > 9)
                    break;
                switch (parsed)
                {
                    case 1:
                        Console.WriteLine($"курс доллара: 1 доллар = {usdRate} рублей\n" +
                            $"курс евро: 1 евро = {eurRate} рублей\n" +
                            $"курс фунтов стерлинга: 1 фунт = {gbpRate} рублей");
                        break;
                    case 2:
                        usdRate = ReadDecimal("введите новый курс доллара: ");
                        break;
                    case 3:
                        eurRate = ReadDecimal("введите новый курс евро: ");
                        break;
                    case 4:
                        gbpRate = ReadDecimal("введите новый курс фунта стерлинга: ");
                        break;
                    case 5:
                        myPurse.Add(new Dollar(ReadDecimal("Введите количество долларов: "), usdRate));
                        break;
                    case 6:
                        myPurse.Add(new Euro(ReadDecimal("Введите количество евро: "), eurRate));
                        break;
                    case 7:
                        myPurse.Add(new Pound(ReadDecimal("Введите количество фунтов стерлинга: "), gbpRate));
                        break;
                    case 8:
                        Console.WriteLine($"Всего {myPurse.TotalInRub()} в рублях");
                        break;
                    case 9:
                        myPurse.PrintContents();
                        break;
                }
            }
        }

        static decimal ReadDecimal(string prompt)
        {
            Console.Write(prompt);
            decimal result;
            while (true)
            {
                Console.WriteLine("Некорректный формат числа. Попробуйте снова.");
                Console.Write(prompt + "\n");

                if (decimal.TryParse(Console.ReadLine(), out result))
                    break;
            }
            return result;
        }
    }
}