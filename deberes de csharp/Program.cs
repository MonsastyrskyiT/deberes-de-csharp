             namespace DelegatesAndEvents
            {
            class DelegateExamples
         {

        public static void ShowCurrentTime()
        {
            Console.WriteLine($"Поточний час: {DateTime.Now:HH:mm:ss}");
        }

        public static void ShowCurrentDate()
        {
            Console.WriteLine($"Поточна дата: {DateTime.Now:dd.MM.yyyy}");
        }
        public static void ShowCurrentDayOfWeek()
        {
            Console.WriteLine($"Поточний день тижня: {DateTime.Now.DayOfWeek}");
        }

        // Метод для підрахунку площі трикутника 
        public static double CalculateTriangleArea(double a, double b, double c)
        {
            // Формула Герона
            double p = (a + b + c) / 2;
            double area = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            return area;
        }

        public static double CalculateRectangleArea(double width, double height)
        {
            return width * height;
        }

        // Додатковий метод для перевірки, чи може існувати трикутник
        public static bool CanTriangleExist(double a, double b, double c)
        {
            return a + b > c && a + c > b && b + c > a;
        }

        public static void DemonstrateDelegates()
        {

            Console.WriteLine("Action делегати:");
            Action showTime = ShowCurrentTime;
            Action showDate = ShowCurrentDate;
            Action showDay = ShowCurrentDayOfWeek;

            // Виклик
            showTime();
            showDate();
            showDay();


            Console.WriteLine("\nВиклик через список делегатів:");
            List<Action> actions = new List<Action> { showTime, showDate, showDay };
            foreach (var action in actions)
            {
                action();
            }

            Console.WriteLine("\nFunc делегати:");

            // Func для площі прямокутника
            Func<double, double, double> rectangleArea = CalculateRectangleArea;
            double width = 5, height = 3;
            Console.WriteLine($"Площа прямокутника {width}x{height} = {rectangleArea(width, height)}");

            Func<double, double, double, double> triangleArea = CalculateTriangleArea;
            double a = 3, b = 4, c = 5;
            Console.WriteLine($"Площа трикутника ({a},{b},{c}) = {triangleArea(a, b, c)}");

            Console.WriteLine("\nPredicate делегати:");
            Predicate<double> isPositive = x => x > 0;
            Predicate<double> isEven = x => x % 2 == 0;

            double number = 10;
            Console.WriteLine($"Число {number} додатнє? {isPositive(number)}");
            Console.WriteLine($"Число {number} парне? {isEven(number)}");

            Predicate<Triangle> isValidTriangle = t =>
                t.SideA + t.SideB > t.SideC &&
                t.SideA + t.SideC > t.SideB &&
                t.SideB + t.SideC > t.SideA;

            Triangle triangle = new Triangle(3, 4, 5);
            Console.WriteLine($"Трикутник зі сторонами {triangle.SideA},{triangle.SideB},{triangle.SideC} існує? {isValidTriangle(triangle)}");
            Console.WriteLine("\nЛямбда-вирази з делегатами:");
            Func<int, int, int> multiply = delegate (int x, int y) { return x * y; };
            Console.WriteLine($"Множення 5 * 3 = {multiply(5, 3)}");
            Func<int, int, int> sum = (x, y) => x + y;
            Console.WriteLine($"Сума 5 + 3 = {sum(5, 3)}");
        }
    }

    class Triangle
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(double a, double b, double c)
        {
            SideA = a;
            SideB = b;
            SideC = c;
        }
    }

    public class CreditCard
    {
        private string cardNumber;
        private string ownerName;
        private DateTime expiryDate;
        private int pin;
        private decimal creditLimit;
        private decimal balance;

        // Властивості
        public string CardNumber
        {
            get => cardNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length != 16)
                    throw new ArgumentException("Номер картки має містити 16 цифр");
                cardNumber = value;
            }
        }

        public string OwnerName
        {
            get => ownerName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ПІБ власника не може бути порожнім");
                ownerName = value;
            }
        }

        public DateTime ExpiryDate
        {
            get => expiryDate;
            set
            {
                if (value < DateTime.Now)
                    throw new ArgumentException("Термін дії картки минув");
                expiryDate = value;
            }
        }

        public int PIN
        {
            get => pin;
            set
            {
                if (value < 1000 || value > 9999)
                    throw new ArgumentException("PIN має складатися з 4 цифр");
                pin = value;
            }
        }

        public decimal CreditLimit
        {
            get => creditLimit;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Кредитний ліміт не може бути від'ємним");
                creditLimit = value;
            }
        }

        public decimal Balance
        {
            get => balance;
            private set => balance = value;
        }

        // доступні кошти 
        public decimal AvailableFunds => balance + creditLimit;

        public event EventHandler<TransactionEventArgs> TransactionMade;
        public event EventHandler<BalanceChangedEventArgs> BalanceChanged;
        public event EventHandler<LimitExceededEventArgs> CreditLimitExceeded;
        public event EventHandler<CardExpiringEventArgs> CardExpiring;

        // Конструктор
        public CreditCard(string cardNumber, string ownerName, DateTime expiryDate,
                         int pin, decimal creditLimit, decimal initialBalance)
        {
            CardNumber = cardNumber;
            OwnerName = ownerName;
            ExpiryDate = expiryDate;
            PIN = pin;
            CreditLimit = creditLimit;
            Balance = initialBalance;

            CheckExpiryDate();
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сума поповнення має бути додатньою");

            decimal oldBalance = balance;
            balance += amount;

            OnBalanceChanged(oldBalance, balance);
            OnTransactionMade("Поповнення", amount);

            Console.WriteLine($"Рахунок поповнено на {amount:C}. Поточний баланс: {balance:C}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сума зняття має бути додатньою");

            // перевірка
            if (amount > AvailableFunds)
            {
                OnCreditLimitExceeded(amount);
                throw new InvalidOperationException($"Недостатньо коштів. Доступно: {AvailableFunds:C}");
            }

            // перевірка
            bool usingCredit = balance - amount < 0;

            decimal oldBalance = balance;
            balance -= amount;

            OnBalanceChanged(oldBalance, balance);
            OnTransactionMade("Зняття", amount);

            if (usingCredit)
                Console.WriteLine($"Увага: Ви використовуєте кредитні кошти!");

            Console.WriteLine($"Знято {amount:C}. Поточний баланс: {balance:C}");
        }

        public bool ValidatePIN(int enteredPin)
        {
            return PIN == enteredPin;
        }
        private void CheckExpiryDate()
        {
            if (expiryDate <= DateTime.Now.AddMonths(1))
            {
                OnCardExpiring();
            }
        }

        protected virtual void OnTransactionMade(string type, decimal amount)
        {
            TransactionMade?.Invoke(this, new TransactionEventArgs(type, amount));
        }

        protected virtual void OnBalanceChanged(decimal oldBalance, decimal newBalance)
        {
            BalanceChanged?.Invoke(this, new BalanceChangedEventArgs(oldBalance, newBalance));
        }

        protected virtual void OnCreditLimitExceeded(decimal requestedAmount)
        {
            CreditLimitExceeded?.Invoke(this, new LimitExceededEventArgs(requestedAmount, AvailableFunds));
        }

        protected virtual void OnCardExpiring()
        {
            CardExpiring?.Invoke(this, new CardExpiringEventArgs(expiryDate));
        }

        // инфа
        public void DisplayInfo()
        {
            Console.WriteLine($"\n=== Інформація про картку ===");
            Console.WriteLine($"Номер картки: {CardNumber}");
            Console.WriteLine($"Власник: {OwnerName}");
            Console.WriteLine($"Термін дії: {ExpiryDate:MM/yyyy}");
            Console.WriteLine($"Баланс: {Balance:C}");
            Console.WriteLine($"Кредитний ліміт: {CreditLimit:C}");
            Console.WriteLine($"Доступно коштів: {AvailableFunds:C}");
        }
    }

    // Класи для передачі даних у подіях
    public class TransactionEventArgs : EventArgs
    {
        public string TransactionType { get; }
        public decimal Amount { get; }
        public DateTime TransactionDate { get; }

        public TransactionEventArgs(string type, decimal amount)
        {
            TransactionType = type;
            Amount = amount;
            TransactionDate = DateTime.Now;
        }
    }

    public class BalanceChangedEventArgs : EventArgs
    {
        public decimal OldBalance { get; }
        public decimal NewBalance { get; }
        public decimal Change => NewBalance - OldBalance;

        public BalanceChangedEventArgs(decimal oldBalance, decimal newBalance)
        {
            OldBalance = oldBalance;
            NewBalance = newBalance;
        }
    }

    public class LimitExceededEventArgs : EventArgs
    {
        public decimal RequestedAmount { get; }
        public decimal AvailableFunds { get; }

        public LimitExceededEventArgs(decimal requested, decimal available)
        {
            RequestedAmount = requested;
            AvailableFunds = available;
        }
    }

    public class CardExpiringEventArgs : EventArgs
    {
        public DateTime ExpiryDate { get; }

        public CardExpiringEventArgs(DateTime expiryDate)
        {
            ExpiryDate = expiryDate;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            DelegateExamples.DemonstrateDelegates();//1

            Console.WriteLine("\n" + new string('=', 50) + "\n");//2


            try
            {
                // CreditCard
                CreditCard card = new CreditCard(
                    cardNumber: "1234567890123456",
                    ownerName: "Іваненко Іван Іванович",
                    expiryDate: DateTime.Now.AddYears(2),
                    pin: 1234,
                    creditLimit: 10000m,
                    initialBalance: 5000m
                );

                // Підписка на події
                card.TransactionMade += (sender, e) =>
                {
                    Console.WriteLine($"[Подія] {e.TransactionType}: {e.Amount:C} о {e.TransactionDate:HH:mm:ss}");
                };

                card.BalanceChanged += (sender, e) =>
                {
                    Console.WriteLine($"[Подія] Зміна балансу: {e.OldBalance:C} -> {e.NewBalance:C} (зміна: {e.Change:C})");
                };

                card.CreditLimitExceeded += (sender, e) =>
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Попередження] Перевищення кредитного ліміту! " +
                                    $"Запит: {e.RequestedAmount:C}, Доступно: {e.AvailableFunds:C}");
                    Console.ResetColor();
                };

                card.CardExpiring += (sender, e) =>
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"[Увага] Термін дії картки закінчується {e.ExpiryDate:MM.yyyy}! " +
                                    "Зверніться до банку для перевипуску.");
                    Console.ResetColor();
                };

                card.DisplayInfo();

                Console.WriteLine("\n1. Поповнення на 2000 грн");
                card.Deposit(2000m);

                Console.WriteLine("\n2. Зняття 3000 грн");
                card.Withdraw(3000m);

                Console.WriteLine("\n3. Спроба зняти 15000 грн (перевищення ліміту)");
                try
                {
                    card.Withdraw(15000m);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }

                
                Console.WriteLine($"\n4. Перевірка PIN 1234: {(card.ValidatePIN(1234) ? "Вірний" : "Невірний")}");
                Console.WriteLine($"Перевірка PIN 0000: {(card.ValidatePIN(0000) ? "Вірний" : "Невірний")}");


                card.DisplayInfo();

                CreditCard expiringCard = new CreditCard(
                    cardNumber: "9876543210987654",
                    ownerName: "Петренко Петро Петрович",
                    expiryDate: DateTime.Now.AddDays(15),
                    pin: 4321,
                    creditLimit: 5000m,
                    initialBalance: 1000m
                );

                expiringCard.CardExpiring += (sender, e) =>
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"[Увага] Термін дії картки закінчується {e.ExpiryDate:MM.yyyy}! " +
                                    "Зверніться до банку для перевипуску.");
                    Console.ResetColor();
                };

                expiringCard.DisplayInfo();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Помилка створення картки: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}