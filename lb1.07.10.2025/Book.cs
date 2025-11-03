using System;

namespace lb1._07._10._2025
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public string Description { get; set; }
        public int DifficultyLevel { get; set; } // 1 - легкая, 2 - средняя, 3 - сложная

        public Book(int id, string title, string author, string genre, string description, int difficultyLevel)
        {
            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            Description = description;
            DifficultyLevel = difficultyLevel;
        }

        public override string ToString()
        {
            return $"{Title} - {Author} ({Genre})";
        }
    }
}
