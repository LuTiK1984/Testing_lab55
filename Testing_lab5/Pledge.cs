using System;
using System.Collections.Generic;
using System.Text;

namespace Testing_lab5
{
    public class Pledge
    {
        public Client Client { get; set; }  // Клиент
        public ItemCategory Category { get; set; }  // Категория товара
        public string Description { get; set; }  // Описание товара
        public DateTime PledgeDate { get; set; }  // Дата сдачи
        public DateTime ReturnDate { get; set; }  // Дата возврата
        public decimal Amount { get; set; }  // Сумма займа
        public decimal Commission { get; set; }  // Комиссионные
    }
}
