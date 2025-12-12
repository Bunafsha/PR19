using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp102
{
// ==================== ЗАДАНИЕ 1: БАНКОМАТ ====================
class NotEnoughMoneyException : Exception
{
    public decimal Balance { get; }
    public decimal Required { get; }

    public NotEnoughMoneyException(decimal balance, decimal required)
        : base($"Недостаточно средств! Баланс: {balance}, нужно: {required}")
    {
        Balance = balance;
        Required = required;
    }
}

class WrongPinException : Exception
{
    public int AttemptsLeft { get; }

    public WrongPinException(int attemptsLeft)
        : base($"Неверный PIN! Осталось попыток: {attemptsLeft}")
    {
        AttemptsLeft = attemptsLeft;
    }
}

class ATM
{
    private decimal balance = 500;
    private int correctPin = 1234;
    private int attemptsLeft = 3;
    private bool isBlocked = false;

    public void Withdraw(decimal amount)
    {
        if (amount > balance)
        {
            throw new NotEnoughMoneyException(balance, amount);
        }
        balance -= amount;
        Console.WriteLine($"Снято {amount}. Новый баланс: {balance}");
    }

    public void EnterPin(int pin)
    {
        if (isBlocked)
        {
            Console.WriteLine("Карта заблокирована!");
            return;
        }

        if (pin == correctPin)
        {
            Console.WriteLine("PIN верный!");
            attemptsLeft = 3; // Сбрасываем попытки
            return;
        }

        attemptsLeft--;
        if (attemptsLeft > 0)
        {
            throw new WrongPinException(attemptsLeft);
        }
        else
        {
            isBlocked = true;
            Console.WriteLine("Карта заблокирована!");
        }
    }

    public void RunDemo()
    {
        Console.WriteLine("=== Задание 1: Банкомат ===");
        Console.WriteLine($"Баланс: {balance}");

        try
        {
            Console.WriteLine("Снимаем 1000...");
            Withdraw(1000);
        }
        catch (NotEnoughMoneyException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Ввод PIN: 0000");
            EnterPin(0000);
        }
        catch (WrongPinException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Ввод PIN: 1111");
            EnterPin(1111);
        }
        catch (WrongPinException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Ввод PIN: 9999");
            EnterPin(9999);
        }
        catch (WrongPinException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

// ==================== ЗАДАНИЕ 2: ИНТЕРНЕТ-МАГАЗИН ====================
class ProductOutOfStockException : Exception
{
    public string ProductName { get; }
    public int AvailableQuantity { get; }

    public ProductOutOfStockException(string productName, int availableQuantity)
        : base($"Товар \"{productName}\" закончился! Осталось: {availableQuantity}")
    {
        ProductName = productName;
        AvailableQuantity = availableQuantity;
    }
}

class Store
{
    private int iphoneStock = 0;

    public void Buy(string productName, int quantity)
    {
        if (productName == "iPhone" && quantity > iphoneStock)
        {
            throw new ProductOutOfStockException(productName, iphoneStock);
        }
        Console.WriteLine($"Куплено {quantity} шт. товара \"{productName}\"");
    }

    public void RunDemo()
    {
        Console.WriteLine("\n=== Задание 2: Интернет-магазин ===");
        try
        {
            Console.WriteLine("Покупаем iPhone — 2 шт.");
            Buy("iPhone", 2);
        }
        catch (ProductOutOfStockException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

// ==================== ЗАДАНИЕ 3: РЕГИСТРАЦИЯ ====================
class LoginAlreadyExistsException : Exception
{
    public string Login { get; }

    public LoginAlreadyExistsException(string login)
        : base($"Логин {login} уже занят!")
    {
        Login = login;
    }
}

class WeakPasswordException : Exception
{
    public WeakPasswordException()
        : base("Слабый пароль! Минимум 6 символов")
    {
    }
}

class UserService
{
    private string[] existingLogins = { "admin", "user1" };

    public void Register(string login, string password)
    {
        // Проверка пароля
        if (password.Length < 6)
        {
            throw new WeakPasswordException();
        }

        // Проверка логина
        foreach (string existingLogin in existingLogins)
        {
            if (existingLogin == login)
            {
                throw new LoginAlreadyExistsException(login);
            }
        }

        Console.WriteLine($"Успешная регистрация: {login}");
    }

    public void RunDemo()
    {
        Console.WriteLine("\n=== Задание 3: Регистрация ===");

        try
        {
            Console.WriteLine("Регистрация: admin, 123");
            Register("admin", "123");
        }
        catch (WeakPasswordException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (LoginAlreadyExistsException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Регистрация: user1, secret123");
            Register("user1", "secret123");
        }
        catch (WeakPasswordException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (LoginAlreadyExistsException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Регистрация: newuser, strongpass");
            Register("newuser", "strongpass");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

// ==================== ЗАДАНИЕ 4: ИГРА ====================
class HeroIsDeadException : Exception
{
    public int FinalHealth { get; }

    public HeroIsDeadException(int finalHealth)
        : base($"Герой погиб! Здоровье стало {finalHealth}")
    {
        FinalHealth = finalHealth;
    }
}

class Game
{
    private int health = 100;

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            throw new HeroIsDeadException(health);
        }
        Console.WriteLine($"Получено урона: {damage}. Здоровье: {health}");
    }

    public void RunDemo()
    {
        Console.WriteLine("\n=== Задание 4: Игра ===");
        Console.WriteLine($"Здоровье: {health}");

        try
        {
            Console.WriteLine("Получаем урон: 150");
            TakeDamage(150);
        }
        catch (HeroIsDeadException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

// ==================== ЗАДАНИЕ 5: БИБЛИОТЕКА ====================
class BookAlreadyTakenException : Exception
{
    public string BookName { get; }
    public string ReaderName { get; }

    public BookAlreadyTakenException(string bookName, string readerName)
        : base($"Книга \"{bookName}\" уже у {readerName}!")
    {
        BookName = bookName;
        ReaderName = readerName;
    }
}

class Library
{
    private string takenBook = null;
    private string currentReader = null;

    public void TakeBook(string bookName, string reader)
    {
        if (takenBook == bookName)
        {
            throw new BookAlreadyTakenException(bookName, currentReader);
        }
        takenBook = bookName;
        currentReader = reader;
        Console.WriteLine($"{reader} берет \"{bookName}\"");
    }

    public void ReturnBook(string bookName)
    {
        if (takenBook == bookName)
        {
            Console.WriteLine($"{currentReader} возвращает книгу");
            takenBook = null;
            currentReader = null;
        }
    }

    public void RunDemo()
    {
        Console.WriteLine("\n=== Задание 5: Библиотека ===");

        try
        {
            Console.WriteLine("Анна берет \"Война и мир\"");
            TakeBook("Война и мир", "Анна");
        }
        catch (BookAlreadyTakenException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Пётр пытается взять \"Война и мир\"");
            TakeBook("Война и мир", "Пётр");
        }
        catch (BookAlreadyTakenException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("Пётр возвращает книгу");
        ReturnBook("Война и мир");
        Console.WriteLine("Теперь можно брать");

        try
        {
            Console.WriteLine("Пётр берет \"Война и мир\"");
            TakeBook("Война и мир", "Пётр");
        }
        catch (BookAlreadyTakenException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

// ==================== ГЛАВНАЯ ПРОГРАММА ====================
class Program
{
    static void Main(string[] args)
    {
        ATM atm = new ATM();
        atm.RunDemo();

        Store store = new Store();
        store.RunDemo();

        UserService userService = new UserService();
        userService.RunDemo();

        Game game = new Game();
        game.RunDemo();

        Library library = new Library();
        library.RunDemo();

        Console.WriteLine("\nВсе демонстрации завершены!");
        Console.ReadKey();
    }
}
}
