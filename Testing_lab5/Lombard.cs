using System;
using System.Collections.Generic;
using System.Text;

namespace Testing_lab5
{
    public class Lombard
    {
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<ItemCategory> Categories { get; set; } = new List<ItemCategory>();
        public List<Pledge> Pledges { get; set; } = new List<Pledge>();

        // Метод 1: Принять товар в залог
        // Возвращает false, если клиент или категория не зарегистрированы
        public bool AcceptPledge(Client client, ItemCategory category,
                                 string description, DateTime returnDate,
                                 decimal amount, decimal commissionRate)
        {
            if (!Clients.Contains(client)) return false;
            if (!Categories.Contains(category)) return false;

            decimal commission = amount * commissionRate / 100m;

            Pledges.Add(new Pledge
            {
                Client = client,
                Category = category,
                Description = description,
                PledgeDate = DateTime.Today,
                ReturnDate = returnDate,
                Amount = amount,
                Commission = commission
            });
            return true;
        }

        // Метод 2: Выкупить товар (клиент забирает залог)
        // Возвращает false, если такого залога нет
        public bool RedeemPledge(Pledge pledge)
        {
            return Pledges.Remove(pledge);
        }

        // Метод 3: Получить список просроченных залогов
        // (дата возврата < сегодня, товар ещё числится)
        public List<Pledge> GetExpiredPledges()
        {
            return Pledges
                .Where(p => p.ReturnDate < DateTime.Today)
                .ToList();
        }

        // Метод 4: Рассчитать суммарные комиссионные по всем залогам
        public decimal GetTotalCommission()
        {
            return Pledges.Sum(p => p.Commission);
        }
    }
}
