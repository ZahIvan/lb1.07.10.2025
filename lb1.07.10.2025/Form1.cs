using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace lb1._07._10._2025
{
    public partial class Form1 : Form
    {
        private TabControl tabControl;
        private List<List<Exercise>> workouts;
        private List<List<CheckBox>> checkBoxes;
        private Label titleLabel;

        public Form1()
        {
            InitializeComponent();
            InitializeWorkouts();
            SetupUI();
        }

        private void InitializeWorkouts()
        {
            workouts = new List<List<Exercise>>
            {
                WorkoutPlan.GetTuesdayWorkout(),    // Вторник - Ноги
                WorkoutPlan.GetThursdayWorkout(),   // Четверг - Спина
                WorkoutPlan.GetSaturdayWorkout()     // Суббота - Грудь/Руки
            };

            checkBoxes = new List<List<CheckBox>>();
            for (int i = 0; i < workouts.Count; i++)
            {
                checkBoxes.Add(new List<CheckBox>());
            }
        }

        private void SetupUI()
        {
            this.Text = "План тренировок на 3 дня";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Заголовок
            titleLabel = new Label
            {
                Text = "💪 План тренировок: Вторник (ноги) | Четверг (спина) | Суббота (грудь/руки)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15),
                ForeColor = Color.FromArgb(30, 30, 30)
            };
            this.Controls.Add(titleLabel);

            // Вкладки
            tabControl = new TabControl
            {
                Location = new Point(20, 60),
                Size = new Size(840, 580),
                Font = new Font("Segoe UI", 10)
            };

            string[] tabNames = { "Вторник - Ноги", "Четверг - Спина", "Суббота - Грудь/Руки" };
            string[] muscleGroups = { "Ноги", "Спина", "Грудь и Руки" };

            for (int i = 0; i < workouts.Count; i++)
            {
                TabPage tabPage = new TabPage(tabNames[i]);
                tabPage.BackColor = Color.White;
                tabPage.Padding = new Padding(10);

                Panel panel = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true
                };

                int yPos = 20;
                Label headerLabel = new Label
                {
                    Text = $"🏋️ Тренировка: {muscleGroups[i]}",
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(10, yPos),
                    ForeColor = Color.FromArgb(50, 120, 200)
                };
                panel.Controls.Add(headerLabel);
                yPos += 40;

                Label equipmentLabel = new Label
                {
                    Text = "📦 Инвентарь: Гантели до 20кг (можно в штангу), Турник",
                    Font = new Font("Segoe UI", 9, FontStyle.Italic),
                    AutoSize = true,
                    Location = new Point(10, yPos),
                    ForeColor = Color.FromArgb(100, 100, 100)
                };
                panel.Controls.Add(equipmentLabel);
                yPos += 35;

                for (int j = 0; j < workouts[i].Count; j++)
                {
                    Exercise exercise = workouts[i][j];

                    // CheckBox для отметки выполнения
                    CheckBox checkBox = new CheckBox
                    {
                        Text = "",
                        Location = new Point(10, yPos),
                        Size = new Size(25, 25),
                        Tag = new Tuple<int, int>(i, j)
                    };
                    checkBox.CheckedChanged += CheckBox_CheckedChanged;
                    checkBoxes[i].Add(checkBox);
                    panel.Controls.Add(checkBox);

                    // Label с информацией об упражнении
                    Label exerciseLabel = new Label
                    {
                        Text = $"{j + 1}. {exercise.Name}",
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        AutoSize = true,
                        Location = new Point(45, yPos + 3),
                        ForeColor = checkBox.Checked ? Color.Gray : Color.FromArgb(30, 30, 30)
                    };
                    panel.Controls.Add(exerciseLabel);
                    yPos += 25;

                    // Подходы и повторения
                    Label setsRepsLabel = new Label
                    {
                        Text = $"   Подходы: {exercise.Sets} | Повторения: {exercise.Reps} | Инвентарь: {exercise.Equipment}",
                        Font = new Font("Segoe UI", 9),
                        AutoSize = true,
                        Location = new Point(45, yPos),
                        ForeColor = Color.FromArgb(80, 80, 80)
                    };
                    panel.Controls.Add(setsRepsLabel);
                    yPos += 20;

                    // Примечания
                    if (!string.IsNullOrEmpty(exercise.Notes))
                    {
                        Label notesLabel = new Label
                        {
                            Text = $"   💡 {exercise.Notes}",
                            Font = new Font("Segoe UI", 8, FontStyle.Italic),
                            AutoSize = true,
                            Location = new Point(45, yPos),
                            ForeColor = Color.FromArgb(120, 120, 120),
                            MaximumSize = new Size(750, 0)
                        };
                        panel.Controls.Add(notesLabel);
                        yPos += 25;
                    }

                    yPos += 10; // Отступ между упражнениями
                }

                // Кнопка сброса прогресса
                Button resetButton = new Button
                {
                    Text = "Сбросить прогресс",
                    Location = new Point(10, yPos + 20),
                    Size = new Size(150, 35),
                    Font = new Font("Segoe UI", 9),
                    BackColor = Color.FromArgb(220, 80, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                resetButton.FlatAppearance.BorderSize = 0;
                resetButton.Tag = i;
                resetButton.Click += ResetButton_Click;
                panel.Controls.Add(resetButton);

                tabPage.Controls.Add(panel);
                tabControl.TabPages.Add(tabPage);
            }

            this.Controls.Add(tabControl);
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox.Tag is Tuple<int, int> tag)
            {
                int workoutIndex = tag.Item1;
                int exerciseIndex = tag.Item2;
                workouts[workoutIndex][exerciseIndex].IsCompleted = checkBox.Checked;

                // Обновляем цвет текста
                UpdateExerciseLabel(workoutIndex, exerciseIndex, checkBox.Checked);
            }
        }

        private void UpdateExerciseLabel(int workoutIndex, int exerciseIndex, bool isCompleted)
        {
            TabPage tabPage = tabControl.TabPages[workoutIndex];
            Panel panel = tabPage.Controls[0] as Panel;
            
            // Находим нужный label (упражнения идут по порядку)
            int labelIndex = 2 + exerciseIndex * 3; // Пропускаем заголовок и оборудование
            if (labelIndex < panel.Controls.Count)
            {
                Label exerciseLabel = panel.Controls[labelIndex] as Label;
                if (exerciseLabel != null)
                {
                    exerciseLabel.ForeColor = isCompleted ? Color.Gray : Color.FromArgb(30, 30, 30);
                    exerciseLabel.Font = new Font("Segoe UI", 10, isCompleted ? FontStyle.Bold | FontStyle.Strikeout : FontStyle.Bold);
                }
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            int workoutIndex = (int)button.Tag;

            foreach (var checkBox in checkBoxes[workoutIndex])
            {
                checkBox.Checked = false;
            }

            MessageBox.Show($"Прогресс для тренировки \"{tabControl.TabPages[workoutIndex].Text}\" сброшен!", 
                "Сброс прогресса", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Метод уже вызывается в конструкторе
        }
    }
}