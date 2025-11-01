using System;
using System.Text;
using System.Windows.Forms;

namespace lb1._07._10._2025
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Инициализация формы
        }

        private void btnTuesday_Click(object sender, EventArgs e)
        {
            StringBuilder workout = new StringBuilder();
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine("         ВТОРНИК - ТРЕНИРОВКА НОГ");
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine();
            workout.AppendLine("1. ПРИСЕДАНИЯ СО ШТАНГОЙ (гантели в штангу)");
            workout.AppendLine("   • 4 подхода x 8-10 повторений");
            workout.AppendLine("   • Вес: 30-40кг (общий)");
            workout.AppendLine("   • Отдых: 2-3 минуты");
            workout.AppendLine();
            workout.AppendLine("2. БОЛГАРСКИЕ СПЛИТ-ПРИСЕДАНИЯ");
            workout.AppendLine("   • 3 подхода x 10-12 повторений (на каждую ногу)");
            workout.AppendLine("   • Гантели по 10-15кг");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("3. РУМЫНСКАЯ ТЯГА (СТАНОВАЯ НА ПРЯМЫХ)");
            workout.AppendLine("   • 4 подхода x 8-10 повторений");
            workout.AppendLine("   • Штанга 30-40кг (общий)");
            workout.AppendLine("   • Отдых: 2-3 минуты");
            workout.AppendLine();
            workout.AppendLine("4. ВЫПАДЫ С ГАНТЕЛЯМИ");
            workout.AppendLine("   • 3 подхода x 12-15 повторений (на каждую ногу)");
            workout.AppendLine("   • Гантели по 8-12кг");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("5. ПОДЪЁМЫ НА НОСКИ СТОЯ");
            workout.AppendLine("   • 4 подхода x 15-20 повторений");
            workout.AppendLine("   • Со штангой 20-30кг");
            workout.AppendLine("   • Отдых: 60 секунд");
            workout.AppendLine();
            workout.AppendLine("6. ЯГОДИЧНЫЙ МОСТИК С ШТАНГОЙ");
            workout.AppendLine("   • 3 подхода x 12-15 повторений");
            workout.AppendLine("   • Вес 20-30кг");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine("ВРЕМЯ ТРЕНИРОВКИ: 60-75 минут");
            workout.AppendLine("ТЕХНИКА ВАЖНЕЕ ВЕСА! Правильная форма!");
            workout.AppendLine("═══════════════════════════════════════════");

            txtWorkoutPlan.Text = workout.ToString();
        }

        private void btnThursday_Click(object sender, EventArgs e)
        {
            StringBuilder workout = new StringBuilder();
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine("        ЧЕТВЕРГ - ТРЕНИРОВКА СПИНЫ");
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine();
            workout.AppendLine("1. ПОДТЯГИВАНИЯ НА ТУРНИКЕ");
            workout.AppendLine("   • 4 подхода x максимум повторений");
            workout.AppendLine("   • Можно использовать резинку для помощи");
            workout.AppendLine("   • Отдых: 2-3 минуты");
            workout.AppendLine();
            workout.AppendLine("2. ТЯГА ШТАНГИ В НАКЛОНЕ");
            workout.AppendLine("   • 4 подхода x 8-10 повторений");
            workout.AppendLine("   • Вес: 30-40кг (общий)");
            workout.AppendLine("   • Отдых: 2-3 минуты");
            workout.AppendLine();
            workout.AppendLine("3. ТЯГА ГАНТЕЛИ ОДНОЙ РУКОЙ В НАКЛОНЕ");
            workout.AppendLine("   • 3 подхода x 10-12 повторений (на каждую руку)");
            workout.AppendLine("   • Гантели по 12-18кг");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("4. ТЯГА ШТАНГИ К ПОДБОРОДКУ (ТРАПЕЦИИ)");
            workout.AppendLine("   • 4 подхода x 10-12 повторений");
            workout.AppendLine("   • Вес: 20-30кг (общий)");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("5. ГИПЕРЭКСТЕНЗИЯ (без отягощения или с гантелью)");
            workout.AppendLine("   • 3 подхода x 12-15 повторений");
            workout.AppendLine("   • Можно держать гантель 10-15кг");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("6. ШРАГИ СО ШТАНГОЙ (ТРАПЕЦИИ)");
            workout.AppendLine("   • 4 подхода x 12-15 повторений");
            workout.AppendLine("   • Вес: 30-40кг (общий)");
            workout.AppendLine("   • Отдых: 60 секунд");
            workout.AppendLine();
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine("ВРЕМЯ ТРЕНИРОВКИ: 60-75 минут");
            workout.AppendLine("ФОКУС НА СЖАТИИ ЛОПАТОК!");
            workout.AppendLine("═══════════════════════════════════════════");

            txtWorkoutPlan.Text = workout.ToString();
        }

        private void btnSaturday_Click(object sender, EventArgs e)
        {
            StringBuilder workout = new StringBuilder();
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine("      СУББОТА - ГРУДЬ + РУКИ");
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine();
            workout.AppendLine("━━━━━━━━ ГРУДЬ ━━━━━━━━");
            workout.AppendLine();
            workout.AppendLine("1. ЖИМ ШТАНГИ ЛЁЖА НА СКАМЬЕ/ПОЛУ");
            workout.AppendLine("   • 4 подхода x 8-10 повторений");
            workout.AppendLine("   • Вес: 30-40кг (общий)");
            workout.AppendLine("   • Отдых: 2-3 минуты");
            workout.AppendLine();
            workout.AppendLine("2. ЖИМ ГАНТЕЛЕЙ ЛЁЖА");
            workout.AppendLine("   • 4 подхода x 10-12 повторений");
            workout.AppendLine("   • Гантели по 12-18кг");
            workout.AppendLine("   • Отдых: 2 минуты");
            workout.AppendLine();
            workout.AppendLine("3. ОТЖИМАНИЯ НА БРУСЬЯХ (если есть)");
            workout.AppendLine("   или ОТЖИМАНИЯ ОТ ПОЛА С НОГАМИ ВВЕРХУ");
            workout.AppendLine("   • 3 подхода x максимум повторений");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("4. РАЗВЕДЕНИЯ ГАНТЕЛЕЙ ЛЁЖА");
            workout.AppendLine("   • 3 подхода x 12-15 повторений");
            workout.AppendLine("   • Гантели по 8-12кг");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("━━━━━━━━ РУКИ ━━━━━━━━");
            workout.AppendLine();
            workout.AppendLine("5. ПОДЪЁМ ШТАНГИ НА БИЦЕПС");
            workout.AppendLine("   • 4 подхода x 8-10 повторений");
            workout.AppendLine("   • Вес: 20-30кг (общий)");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("6. МОЛОТКИ С ГАНТЕЛЯМИ");
            workout.AppendLine("   • 3 подхода x 10-12 повторений");
            workout.AppendLine("   • Гантели по 10-15кг");
            workout.AppendLine("   • Отдых: 60 секунд");
            workout.AppendLine();
            workout.AppendLine("7. КОНЦЕНТРИРОВАННЫЕ ПОДЪЁМЫ ГАНТЕЛИ");
            workout.AppendLine("   • 3 подхода x 10-12 повторений (на каждую руку)");
            workout.AppendLine("   • Гантель 10-15кг");
            workout.AppendLine("   • Отдых: 60 секунд");
            workout.AppendLine();
            workout.AppendLine("8. ЖИМ ШТАНГИ УЗКИМ ХВАТОМ НА ТРИЦЕПС");
            workout.AppendLine("   • 4 подхода x 8-10 повторений");
            workout.AppendLine("   • Вес: 20-30кг (общий)");
            workout.AppendLine("   • Отдых: 90 секунд");
            workout.AppendLine();
            workout.AppendLine("9. РАЗГИБАНИЯ НА ТРИЦЕПС С ГАНТЕЛЬЮ");
            workout.AppendLine("   • 3 подхода x 10-12 повторений (на каждую руку)");
            workout.AppendLine("   • Гантель 8-12кг");
            workout.AppendLine("   • Отдых: 60 секунд");
            workout.AppendLine();
            workout.AppendLine("10. ОТЖИМАНИЯ ОТ СКАМЬИ НА ТРИЦЕПС");
            workout.AppendLine("    • 3 подхода x 10-15 повторений");
            workout.AppendLine("    • Отдых: 60 секунд");
            workout.AppendLine();
            workout.AppendLine("═══════════════════════════════════════════");
            workout.AppendLine("ВРЕМЯ ТРЕНИРОВКИ: 75-90 минут");
            workout.AppendLine("ПОЛНЫЙ КОНТРОЛЬ ДВИЖЕНИЯ!");
            workout.AppendLine("═══════════════════════════════════════════");

            txtWorkoutPlan.Text = workout.ToString();
        }
    }
}
