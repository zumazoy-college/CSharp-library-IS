using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Library
{
    public class Person
    {
        protected string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }

        public string GetName()
        {
            return Name;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Имя: {Name}");
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            IsAvailable = true;
        }

        public void SetAvailability(bool isAvailable)
        {
            IsAvailable = isAvailable;
        }

        public override string ToString()
        {
            return $"{Title} от {Author} ({(IsAvailable ? "Доступна" : "Выдана")})";
        }
    }

    public class User : Person
    {
        private List<Book> _borrowedBooks;

        public User(string name) : base(name)
        {
            _borrowedBooks = new List<Book>();
        }

        public void BorrowBook(Book book)
        {
            if (book.IsAvailable)
            {
                book.SetAvailability(false);
                _borrowedBooks.Add(book);
                Console.WriteLine($"{Name} взял книгу: {book.Title}");
            }
            else
            {
                Console.WriteLine($"{book.Title} уже выдана.");
            }
        }

        public void ReturnBook(Book book)
        {
            if (_borrowedBooks.Contains(book))
            {
                book.SetAvailability(true);
                _borrowedBooks.Remove(book);
                Console.WriteLine($"{Name} вернул книгу: {book.Title}");
            }
            else
            {
                Console.WriteLine($"{Name} не брал книгу: {book.Title}");
            }
        }

        // Вывод списка взятых книг
        public void ListBorrowedBooks()
        {
            if (_borrowedBooks.Count == 0)
            {
                Console.WriteLine("Вы не взяли ещё ни одной книги!");
                return;
            }

            Console.WriteLine($"Книги, взятые {Name}:");
            for (int i = 0; i < _borrowedBooks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_borrowedBooks[i]}");
            }
        }

        // Получение списка взятых книг
        public List<Book> GetBorrowedBooks()
        {
            return _borrowedBooks;
        }

        // Получение названий взятых книг
        public List<string> GetBorrowedBookTitles()
        {
            return _borrowedBooks.Select(b => b.Title).ToList();
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            ListBorrowedBooks();
        }
    }

    public class Librarian : Person
    {
        public Librarian(string name) : base(name) { }

        public void AddBook(Library library, Book book)
        {
            if (library.GetBookByTitleAndAuthor(book.Title, book.Author) != null)
            {
                Console.WriteLine("Книга с таким названием и автором уже существует.");
                return;
            }

            library.AddBook(book);
            Console.WriteLine($"{Name} добавил книгу: {book.Title}");
        }

        public void RemoveBook(Library library)
        {
            var availableBooks = library.GetAvailableBooks();
            if (availableBooks.Count == 0)
            {
                Console.WriteLine("Нет доступных книг для удаления.");
                return;
            }

            Console.WriteLine("Список доступных книг:");
            for (int i = 0; i < availableBooks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableBooks[i]}");
            }

            Console.WriteLine("Введите номер книги для удаления:");
            if (int.TryParse(Console.ReadLine(), out int bookNumber) && bookNumber > 0 && bookNumber <= availableBooks.Count)
            {
                var book = availableBooks[bookNumber - 1];
                library.RemoveBook(book);
                Console.WriteLine($"{Name} удалил книгу: {book.Title}");
            }
            else
            {
                Console.WriteLine("Неверный номер книги.");
            }
        }

        public void RegisterUser(Library library, User user)
        {
            if (library.GetUserByName(user.GetName()) != null)
            {
                Console.WriteLine("Пользователь с таким именем уже существует.");
                return;
            }

            library.AddUser(user);
            Console.WriteLine($"{Name} зарегистрировал пользователя: {user.GetName()}");
        }

        // Вывод списка всех пользователей
        public void ListAllUsers(Library library)
        {
            var users = library.GetAllUsers();
            if (users.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных пользователей.");
                return;
            }

            Console.WriteLine("Список всех пользователей:");
            foreach (var user in users)
            {
                Console.WriteLine(user.GetName());
            }
        }

        // Вывод списка всех книг
        public void ListAllBooks(Library library)
        {
            var books = library.GetAllBooks();
            if (books.Count == 0)
            {
                Console.WriteLine("В библиотеке нет книг.");
                return;
            }

            Console.WriteLine("Список всех книг:");
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Роль: Библиотекарь");
        }
    }

    public class Library
    {
        private List<Book> _books; // Список книг
        private List<User> _users; // Список пользователей
        private List<Librarian> _librarians; // Список библиотекарей

        public Library()
        {
            _books = new List<Book>();
            _users = new List<User>();
            _librarians = new List<Librarian>();
        }

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public List<User> GetAllUsers()
        {
            return _users;
        }

        public List<Librarian> GetAllLibrarians()
        {
            return _librarians;
        }

        public Book GetBookByTitleAndAuthor(string title, string author)
        {
            return _books.FirstOrDefault(b => b.Title == title && b.Author == author);
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
        }

        public void RemoveBook(Book book)
        {
            _books.Remove(book);
        }

        public void AddUser(User user)
        {
            _users.Add(user);
        }

        public User GetUserByName(string name)
        {
            return _users.FirstOrDefault(u => u.GetName() == name);
        }

        public List<Book> GetAvailableBooks()
        {
            return _books.Where(b => b.IsAvailable).ToList();
        }

        // Сохранение данных в файлы
        public void SaveData()
        {
            try
            {
                File.WriteAllLines("books.txt", _books.Select(b => $"{b.Title},{b.Author},{b.IsAvailable}"));
                File.WriteAllLines("users.txt", _users.Select(u => $"{u.GetName()},{string.Join(";", u.GetBorrowedBookTitles())}"));
                File.WriteAllLines("librarians.txt", _librarians.Select(l => l.GetName()));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении данных: {ex.Message}");
            }
        }

        // Загрузка данных из файлов
        public void LoadData()
        {
            try
            {
                if (File.Exists("books.txt"))
                {
                    var bookLines = File.ReadAllLines("books.txt");
                    foreach (var line in bookLines)
                    {
                        var parts = line.Split(',');
                        var book = new Book(parts[0], parts[1]);
                        book.SetAvailability(bool.Parse(parts[2]));
                        _books.Add(book);
                    }
                }

                if (File.Exists("users.txt"))
                {
                    var userLines = File.ReadAllLines("users.txt");
                    foreach (var line in userLines)
                    {
                        var parts = line.Split(',');
                        var user = new User(parts[0]);
                        if (parts.Length > 1 && !string.IsNullOrEmpty(parts[1]))
                        {
                            var borrowedBooks = parts[1].Split(';');
                            foreach (var bookTitle in borrowedBooks)
                            {
                                var book = _books.FirstOrDefault(b => b.Title == bookTitle);
                                if (book != null)
                                {
                                    user.BorrowBook(book);
                                    book.SetAvailability(false);
                                }
                            }
                        }
                        _users.Add(user);
                    }
                }

                if (File.Exists("librarians.txt"))
                {
                    var librarianLines = File.ReadAllLines("librarians.txt");
                    foreach (var line in librarianLines)
                    {
                        _librarians.Add(new Librarian(line));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке данных: {ex.Message}");
            }
        }
    }

    // Основной класс
    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            library.LoadData();

            while (true)
            {
                try
                {
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Выберите роль: (1) Библиотекарь, (2) Пользователь, (3) Выход");
                    int role = int.Parse(Console.ReadLine());

                    if (role == 1)
                    {
                        Console.WriteLine("Введите имя библиотекаря:");
                        string name = Console.ReadLine();
                        var librarian = library.GetAllLibrarians().FirstOrDefault(l => l.GetName() == name);

                        if (librarian == null)
                        {
                            Console.WriteLine("Библиотекарь с таким именем не найден.");
                            continue;
                        }

                        while (true)
                        {
                            Console.WriteLine("------------------------------------");
                            Console.WriteLine("1. Добавить книгу 2. Удалить книгу 3. Зарегистрировать пользователя\n4. Список всех пользователей 5. Список всех книг 6. Выход");
                            int choice = int.Parse(Console.ReadLine());

                            if (choice == 1)
                            {
                                Console.WriteLine("Введите название книги:");
                                string title = Console.ReadLine();
                                Console.WriteLine("Введите автора книги:");
                                string author = Console.ReadLine();
                                librarian.AddBook(library, new Book(title, author));
                            }
                            else if (choice == 2)
                            {
                                librarian.RemoveBook(library);
                            }
                            else if (choice == 3)
                            {
                                Console.WriteLine("Введите имя пользователя:");
                                string userName = Console.ReadLine();
                                librarian.RegisterUser(library, new User(userName));
                            }
                            else if (choice == 4)
                            {
                                librarian.ListAllUsers(library);
                            }
                            else if (choice == 5)
                            {
                                librarian.ListAllBooks(library);
                            }
                            else if (choice == 6)
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Неверный выбор. Попробуйте снова.");
                            }
                        }
                    }
                    else if (role == 2)
                    {
                        Console.WriteLine("Введите имя пользователя:");
                        string name = Console.ReadLine();
                        User user = library.GetAllUsers().FirstOrDefault(u => u.GetName() == name);

                        if (user == null)
                        {
                            Console.WriteLine("Пользователь с таким именем не найден. Хотите зарегистрироваться? (да/нет)");
                            string response = Console.ReadLine();
                            if (response.ToLower() == "да")
                            {
                                user = new User(name);
                                library.AddUser(user);
                                Console.WriteLine($"Пользователь {name} зарегистрирован.");
                            }
                            else
                            {
                                continue;
                            }
                        }

                        while (true)
                        {
                            Console.WriteLine("------------------------------------");
                            Console.WriteLine("1. Просмотреть доступные книги, 2. Взять книгу, 3. Вернуть книгу\n4. Список взятых книг, 5. Выход");
                            int choice = int.Parse(Console.ReadLine());
                            if (choice == 1)
                            {
                                var availableBooks = library.GetAvailableBooks();
                                if (availableBooks.Count == 0)
                                {
                                    Console.WriteLine("Нет доступных книг.");
                                    continue;
                                }

                                Console.WriteLine("Список доступных книг:");
                                for (int i = 0; i < availableBooks.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {availableBooks[i]}");
                                }
                            }
                            else if (choice == 2)
                            {
                                var availableBooks = library.GetAvailableBooks();
                                if (availableBooks.Count == 0)
                                {
                                    Console.WriteLine("Нет доступных книг.");
                                    continue;
                                }

                                Console.WriteLine("Список доступных книг:");
                                for (int i = 0; i < availableBooks.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {availableBooks[i]}");
                                }

                                Console.WriteLine("Введите номер книги, чтобы взять:");
                                if (int.TryParse(Console.ReadLine(), out int bookNumber) && bookNumber > 0 && bookNumber <= availableBooks.Count)
                                {
                                    var book = availableBooks[bookNumber - 1];
                                    user.BorrowBook(book);
                                }
                                else
                                {
                                    Console.WriteLine("Неверный номер книги.");
                                }
                            }
                            else if (choice == 3)
                            {
                                var borrowedBooks = user.GetBorrowedBooks();
                                if (borrowedBooks.Count == 0)
                                {
                                    Console.WriteLine("Вы не взяли ещё ни одной книги!");
                                    continue;
                                }

                                Console.WriteLine("Список взятых книг:");
                                for (int i = 0; i < borrowedBooks.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {borrowedBooks[i]}");
                                }

                                Console.WriteLine("Введите номер книги, чтобы вернуть:");
                                if (int.TryParse(Console.ReadLine(), out int bookNumber) && bookNumber > 0 && bookNumber <= borrowedBooks.Count)
                                {
                                    var book = borrowedBooks[bookNumber - 1];
                                    user.ReturnBook(book);
                                }
                                else
                                {
                                    Console.WriteLine("Неверный номер книги.");
                                }
                            }
                            else if (choice == 4)
                            {
                                user.ListBorrowedBooks();
                            }
                            else if (choice == 5)
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Неверный выбор. Попробуйте снова.");
                            }
                        }
                    }
                    else if (role == 3)
                    {
                        Console.WriteLine("Выход из программы.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введено нечисловое значение. Попробуйте снова.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                }
            }

            library.SaveData();
        }
    }
}