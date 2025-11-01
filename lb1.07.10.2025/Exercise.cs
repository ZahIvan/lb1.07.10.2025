using System;

namespace lb1._07._10._2025
{
    public class Exercise
    {
        public string Name { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public string Equipment { get; set; }
        public string Notes { get; set; }
        public bool IsCompleted { get; set; }

        public Exercise(string name, int sets, int reps, string equipment, string notes = "")
        {
            Name = name;
            Sets = sets;
            Reps = reps;
            Equipment = equipment;
            Notes = notes;
            IsCompleted = false;
        }

        public override string ToString()
        {
            return $"{Name} - {Sets}x{Reps} ({Equipment})";
        }
    }
}