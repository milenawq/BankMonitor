namespace BankMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();

            Thread t1 = new Thread(() => bank.Withdraw(1200));
            Thread t2 = new Thread(() => bank.Withdraw(1000));
            Thread t3 = new Thread(() => bank.Deposit(500));

            t1.Start();
            t2.Start();
            t3.Start();

            t1.Join();
            t2.Join();
            t3.Join();

            Console.WriteLine($"Кінцевий баланс: {bank.Balance}");

        }
    }

    public class Bank
    {
        public int Balance = 2000;

        private object locker = new object();

        public void Withdraw(object obj)
        {
            int money = (int)obj;

            lock (locker)
            {

                if (Balance >= money)
                {
                    Thread.Sleep(1000);
                    Balance -= money;

                    Console.WriteLine($"Знято {money}. Залишок: {Balance}");
                }
                else
                {
                    Console.WriteLine($"Недостатньо коштів. Баланс: {Balance}");
                }
            }
        }

        public void Deposit(object obj)
        {
            int money = (int)obj;

            lock (locker)
            {
                Thread.Sleep(1000);
                Balance += money;

                Console.WriteLine($"Поповнення успішне. Баланс: {Balance}");
            }
        }
    }
}
