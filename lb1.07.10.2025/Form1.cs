using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lb1._07._10._2025
{
    public partial class Form1 : Form
    {
        private List<Book> allBooks;
        private List<Book> recommendedBooks;

        public Form1()
        {
            InitializeComponent();
            InitializeBooks();
            LoadRecommendedBooks();
        }

        private void InitializeBooks()
        {
            // Список книг для начинающих читателей
            allBooks = new List<Book>
            {
                // Фантастика и фэнтези
                new Book(1, "Гарри Поттер и философский камень", "Дж. К. Роулинг", "Фэнтези", "История о мальчике-волшебнике", 1),
                new Book(2, "Хоббит, или Туда и обратно", "Дж. Р. Р. Толкин", "Фэнтези", "Приключения Бильбо Бэггинса", 1),
                new Book(3, "Маленький принц", "Антуан де Сент-Экзюпери", "Философская сказка", "Философская сказка о дружбе и любви", 1),
                
                // Классика
                new Book(4, "Мастер и Маргарита", "Михаил Булгаков", "Классика", "Мистический роман о добре и зле", 2),
                new Book(5, "Преступление и наказание", "Фёдор Достоевский", "Классика", "Психологический роман", 3),
                new Book(6, "Война и мир", "Лев Толстой", "Классика", "Эпический роман о войне 1812 года", 3),
                
                // Детективы
                new Book(7, "Убийство в Восточном экспрессе", "Агата Кристи", "Детектив", "Классический детектив", 1),
                new Book(8, "Шерлок Холмс", "Артур Конан Дойл", "Детектив", "Сборник рассказов о знаменитом сыщике", 1),
                
                // Современная проза
                new Book(9, "Три товарища", "Эрих Мария Ремарк", "Современная проза", "Роман о дружбе и любви", 2),
                new Book(10, "Над пропастью во ржи", "Джером Сэлинджер", "Современная проза", "История подростка", 2),
                
                // Приключения
                new Book(11, "Остров сокровищ", "Роберт Льюис Стивенсон", "Приключения", "Классический приключенческий роман", 1),
                new Book(12, "Три мушкетёра", "Александр Дюма", "Приключения", "Приключения д'Артаньяна", 2),
                
                // Научная фантастика
                new Book(13, "Марсианин", "Энди Уир", "Научная фантастика", "История выживания на Марсе", 2),
                new Book(14, "1984", "Джордж Оруэлл", "Антиутопия", "Роман-антиутопия о тоталитаризме", 2),
                
                // Легкое чтение
                new Book(15, "Дневник слабака", "Джефф Кинни", "Детская литература", "Весёлые истории из жизни школьника", 1),
                new Book(16, "Алиса в Стране чудес", "Льюис Кэрролл", "Сказка", "Фантастическая история девочки Алисы", 1)
            };

            // Заполняем комбобокс жанрами
            var genres = allBooks.Select(b => b.Genre).Distinct().ToList();
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Все жанры");
            foreach (var genre in genres)
            {
                comboBox1.Items.Add(genre);
            }
            comboBox1.SelectedIndex = 0;
        }

        private void LoadRecommendedBooks()
        {
            recommendedBooks = allBooks.Where(b => b.DifficultyLevel == 1).ToList();
            UpdateBookList();
        }

        private void UpdateBookList()
        {
            listAddProducts.Items.Clear();
            foreach (var book in recommendedBooks)
            {
                listAddProducts.Items.Add(book.ToString());
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Метод LoadRecommendedBooks уже вызывается в конструкторе
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (listAddProducts.SelectedItem != null)
            {
                string selectedBook = listAddProducts.SelectedItem.ToString();
                Book book = recommendedBooks.FirstOrDefault(b => b.ToString() == selectedBook);
                
                if (book != null)
                {
                    string message = $"Рекомендация для вас:\n\n" +
                                   $"Название: {book.Title}\n" +
                                   $"Автор: {book.Author}\n" +
                                   $"Жанр: {book.Genre}\n" +
                                   $"Описание: {book.Description}\n" +
                                   $"Уровень сложности: " + 
                                   (book.DifficultyLevel == 1 ? "Лёгкий (отлично для начинающих!)" :
                                    book.DifficultyLevel == 2 ? "Средний" : "Сложный");
                    
                    MessageBox.Show(message, "Информация о книге", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу из списка", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void listAddProducts_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            // Можно добавить обработку выбора книги
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            // Очистка списка и фильтрация по жанру
            LoadRecommendedBooks();
            textBox23.Text = "";
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            // Фильтрация книг по выбранному жанру
            if (comboBox1.SelectedItem != null)
            {
                string selectedGenre = comboBox1.SelectedItem.ToString();
                
                if (selectedGenre == "Все жанры")
                {
                    recommendedBooks = allBooks.Where(b => b.DifficultyLevel == 1).ToList();
                }
                else
                {
                    recommendedBooks = allBooks.Where(b => b.Genre == selectedGenre && b.DifficultyLevel == 1).ToList();
                    
                    if (recommendedBooks.Count == 0)
                    {
                        recommendedBooks = allBooks.Where(b => b.Genre == selectedGenre).ToList();
                        MessageBox.Show($"В жанре '{selectedGenre}' нет книг для начинающих. Показаны все книги этого жанра.", 
                                      "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                
                UpdateBookList();
                textBox23.Text = $"Найдено книг: {recommendedBooks.Count}";
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Автоматическая фильтрация при изменении жанра
            button3_Click_1(sender, e);
        }
    }
}
