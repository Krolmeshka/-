using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace БинарныйПоиск
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // ОТСОРТИРОВАННЫЙ массив (обязательное условие!)
            int[] data = { 5, 12, 23, 31, 45, 56, 67, 78, 89, 94 };

            // Очищаем результаты
            listBoxResults.Items.Clear();

            // Пытаемся преобразовать введенный текст в число
            if (!int.TryParse(textBoxInput.Text, out int searchValue))
            {
                listBoxResults.Items.Add("Введите целое число");
                return;
            }

            // БИНАРНЫЙ ПОИСК (ручная реализация)
            int left = 0;
            int right = data.Length - 1;
            int foundIndex = -1;

            while (left <= right)
            {
                int middle = (left + right) / 2;

                if (data[middle] == searchValue)
                {
                    foundIndex = middle;
                    break;
                }
                else if (data[middle] < searchValue)
                {
                    left = middle + 1; // Ищем в правой половине
                }
                else
                {
                    right = middle - 1; // Ищем в левой половине
                }
            }

            // Вывод результата
            if (foundIndex != -1)
            {
                listBoxResults.Items.Add($"Число {searchValue} найдено! Индекс: {foundIndex}");

                // Показываем соседние элементы для наглядности
                if (foundIndex > 0)
                    listBoxResults.Items.Add($"  Левее: {data[foundIndex - 1]}");
                if (foundIndex < data.Length - 1)
                    listBoxResults.Items.Add($"  Правее: {data[foundIndex + 1]}");
            }
            else
            {
                listBoxResults.Items.Add($"Число {searchValue} не найдено");

                // Показываем диапазон, где могло быть число
                for (int i = 0; i < data.Length; i++)
                {
                    if (data[i] > searchValue)
                    {
                        if (i == 0)
                            listBoxResults.Items.Add($"Число меньше {data[0]}");
                        else
                            listBoxResults.Items.Add($"Число находится между {data[i - 1]} и {data[i]}");
                        break;
                    }
                }
            }

            // Отображаем весь массив
            listBoxResults.Items.Add("");
            listBoxResults.Items.Add($"Массив: {string.Join(", ", data)}");
        }

        private void textBoxInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
