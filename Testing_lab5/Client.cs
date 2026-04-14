using System;
using System.Collections.Generic;
using System.Text;

namespace Testing_lab5
{
    public class Client
    {
        public string LastName { get; set; }   // Фамилия
        public string FirstName { get; set; }   // Имя
        public string MiddleName { get; set; }   // Отчество
        public string PassportNumber { get; set; } // Номер паспорта
        public string PassportSeries { get; set; } // Серия паспорта
        public DateTime PassportDate { get; set; } // Дата выдачи
    }
}
