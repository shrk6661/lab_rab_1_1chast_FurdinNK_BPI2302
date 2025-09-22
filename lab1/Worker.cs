using System;

namespace lab_rab_1_1chast_FurdinNK_BPI2302
{
    /// <summary>
    /// Класс, представляющий работника.
    /// </summary>
    public class Worker
    {
        // Поля класса
        private string _surname;   // Фамилия работника
        private string _position;  // Должность работника
        private double _salary;    // Оклад работника

        /// <summary>
        /// Конструктор класса Worker.
        /// </summary>
        /// <param name="surname">Фамилия</param>
        /// <param name="position">Должность</param>
        /// <param name="salary">Оклад</param>
        public Worker(string surname, string position, double salary)
        {
            Surname = surname;
            Position = position;
            Salary = salary;
        }

        // Свойство для доступа к полю _surname
        public string Surname
        {
            get { return _surname; }
            set { _surname = value; }
        }

        // Свойство для доступа к полю _position
        public string Position
        {
            get { return _position; }
            set { _position = value; }
        }

        // Свойство для доступа к полю _salary с проверкой
        public double Salary
        {
            get { return _salary; }
            set
            {
                if (value >= 0) // Валидация: оклад не может быть отрицательным
                    _salary = value;
                else
                    throw new ArgumentException("Оклад не может быть отрицательным.");
            }
        }

        /// <summary>
        /// Метод 1: Увеличивает оклад на 15%.
        /// </summary>
        public void IncreaseSalaryBy15Percent()
        {
            Salary *= 1.15; // Увеличиваем оклад на 15%
        }

        /// <summary>
        /// Метод 2: Если фамилия начинается с "Иван", присваивает должность "инженер".
        /// </summary>
        public void CheckSurnameAndSetEngineer()
        {
            // Проверяем, начинается ли фамилия с "Иван" (регистронезависимо)
            if (Surname?.StartsWith("Иван", StringComparison.OrdinalIgnoreCase) == true)
            {
                Position = "инженер";
            }
        }

        /// <summary>
        /// Переопределение метода ToString() для удобного вывода информации о работнике.
        /// </summary>
        /// <returns>Строка с данными о работнике.</returns>
        public override string ToString()
        {
            return $"Фамилия: {Surname}, Должность: {Position}, Оклад: {Salary:F2} руб.";
        }
    }
}