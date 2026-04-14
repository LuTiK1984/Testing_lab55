using Lab5_Lombard;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using Testing_lab5;

namespace Lab5_Lombard.Tests
{
    [TestClass]
    public class LombardTests
    {
        // Вспомогательный метод: готовый ломбард с клиентом и категорией
        private Lombard CreateLombard(out Client client, out ItemCategory category)
        {
            var lombard = new Lombard();

            client = new Client
            {
                LastName = "Иванов",
                FirstName = "Иван",
                MiddleName = "Иванович",
                PassportSeries = "4500",
                PassportNumber = "123456",
                PassportDate = new DateTime(2015, 3, 1)
            };
            category = new ItemCategory { Name = "Электроника", Remark = "Бытовая" };

            lombard.Clients.Add(client);
            lombard.Categories.Add(category);
            return lombard;
        }

        // ТЕСТЫ СВОЙСТВ вспомогательных классов

        [TestMethod]
        public void Client_Properties_SetAndGet()
        {
            // Проверяем, что свойства класса Client корректно сохраняются
            var client = new Client
            {
                LastName = "Петров",
                FirstName = "Пётр",
                MiddleName = "Петрович",
                PassportSeries = "4501",
                PassportNumber = "654321",
                PassportDate = new DateTime(2018, 6, 15)
            };

            Assert.AreEqual("Петров", client.LastName);
            Assert.AreEqual("Пётр", client.FirstName);
            Assert.AreEqual("Петрович", client.MiddleName);
            Assert.AreEqual("4501", client.PassportSeries);
            Assert.AreEqual("654321", client.PassportNumber);
            Assert.AreEqual(new DateTime(2018, 6, 15), client.PassportDate);
        }

        [TestMethod]
        public void ItemCategory_Properties_SetAndGet()
        {
            var cat = new ItemCategory { Name = "Ювелирка", Remark = "Золото и серебро" };

            Assert.AreEqual("Ювелирка", cat.Name);
            Assert.AreEqual("Золото и серебро", cat.Remark);
        }

        [TestMethod]
        public void Pledge_Properties_SetAndGet()
        {
            var client = new Client { LastName = "Сидоров" };
            var category = new ItemCategory { Name = "Инструменты" };
            var date = new DateTime(2024, 1, 10);

            var pledge = new Pledge
            {
                Client = client,
                Category = category,
                Description = "Дрель Bosch",
                PledgeDate = date,
                ReturnDate = date.AddMonths(1),
                Amount = 5000m,
                Commission = 250m
            };

            Assert.AreEqual(client, pledge.Client);
            Assert.AreEqual(category, pledge.Category);
            Assert.AreEqual("Дрель Bosch", pledge.Description);
            Assert.AreEqual(5000m, pledge.Amount);
            Assert.AreEqual(250m, pledge.Commission);
        }

        // ТЕСТЫ СВОЙСТВ-СПИСКОВ класса Lombard

        [TestMethod]
        public void Lombard_Lists_InitiallyEmpty()
        {
            // После создания ломбарда все списки пусты
            var lombard = new Lombard();
            Assert.AreEqual(0, lombard.Clients.Count);
            Assert.AreEqual(0, lombard.Categories.Count);
            Assert.AreEqual(0, lombard.Pledges.Count);
        }

        [TestMethod]
        public void Lombard_Clients_CanAddClient()
        {
            var lombard = new Lombard();
            var client = new Client { LastName = "Тестов" };
            lombard.Clients.Add(client);
            Assert.AreEqual(1, lombard.Clients.Count);
            Assert.AreSame(client, lombard.Clients[0]);
        }

        // ТЕСТЫ метода AcceptPledge

        [TestMethod]
        public void AcceptPledge_ValidData_ReturnsTrue()
        {
            // Клиент и категория зарегистрированы → метод должен вернуть true
            // и добавить залог в список
            var lombard = CreateLombard(out var client, out var category);
            var returnDate = DateTime.Today.AddMonths(1);

            bool result = lombard.AcceptPledge(client, category,
                                               "Ноутбук Lenovo", returnDate,
                                               15000m, 5m);

            Assert.IsTrue(result);
            Assert.AreEqual(1, lombard.Pledges.Count);
        }

        [TestMethod]
        public void AcceptPledge_CommissionCalculatedCorrectly()
        {
            // При ставке 5% от 10 000 комиссия должна быть 500
            var lombard = CreateLombard(out var client, out var category);

            lombard.AcceptPledge(client, category, "Телефон",
                                 DateTime.Today.AddMonths(1), 10000m, 5m);

            Assert.AreEqual(500m, lombard.Pledges[0].Commission);
        }

        [TestMethod]
        public void AcceptPledge_ClientNotRegistered_ReturnsFalse()
        {
            // Клиент не добавлен в ломбард → метод должен вернуть false
            var lombard = new Lombard();
            var category = new ItemCategory { Name = "Техника" };
            lombard.Categories.Add(category);

            var unknownClient = new Client { LastName = "Чужой" };

            bool result = lombard.AcceptPledge(unknownClient, category,
                                               "Планшет",
                                               DateTime.Today.AddMonths(1),
                                               8000m, 5m);

            Assert.IsFalse(result);
            Assert.AreEqual(0, lombard.Pledges.Count);
        }

        [TestMethod]
        public void AcceptPledge_CategoryNotRegistered_ReturnsFalse()
        {
            // Категория не добавлена → метод должен вернуть false
            var lombard = new Lombard();
            var client = new Client { LastName = "Иванов" };
            lombard.Clients.Add(client);

            var unknownCategory = new ItemCategory { Name = "Неизвестная" };

            bool result = lombard.AcceptPledge(client, unknownCategory,
                                               "Кольцо",
                                               DateTime.Today.AddMonths(1),
                                               3000m, 5m);

            Assert.IsFalse(result);
        }

        // ТЕСТЫ метода RedeemPledge

        [TestMethod]
        public void RedeemPledge_ExistingPledge_ReturnsTrueAndRemoves()
        {
            var lombard = CreateLombard(out var client, out var category);
            lombard.AcceptPledge(client, category, "Фотоаппарат",
                                 DateTime.Today.AddMonths(1), 7000m, 5m);

            var pledge = lombard.Pledges[0];
            bool result = lombard.RedeemPledge(pledge);

            Assert.IsTrue(result);
            Assert.AreEqual(0, lombard.Pledges.Count);
        }

        [TestMethod]
        public void RedeemPledge_NonExistingPledge_ReturnsFalse()
        {
            // Пытаемся выкупить залог, которого нет в списке
            var lombard = new Lombard();
            var fakePledge = new Pledge { Description = "Несуществующий" };

            bool result = lombard.RedeemPledge(fakePledge);

            Assert.IsFalse(result);
        }

        // ТЕСТЫ метода GetExpiredPledges

        [TestMethod]
        public void GetExpiredPledges_ReturnsOnlyExpired()
        {
            var lombard = CreateLombard(out var client, out var category);

            // Просроченный залог (дата возврата в прошлом)
            lombard.Pledges.Add(new Pledge
            {
                Client = client,
                Category = category,
                Description = "Часы",
                PledgeDate = DateTime.Today.AddDays(-30),
                ReturnDate = DateTime.Today.AddDays(-5),
                Amount = 2000m,
                Commission = 100m
            });

            // Активный залог (дата возврата в будущем)
            lombard.Pledges.Add(new Pledge
            {
                Client = client,
                Category = category,
                Description = "Кольцо",
                PledgeDate = DateTime.Today,
                ReturnDate = DateTime.Today.AddMonths(1),
                Amount = 3000m,
                Commission = 150m
            });

            var expired = lombard.GetExpiredPledges();

            Assert.AreEqual(1, expired.Count);
            Assert.AreEqual("Часы", expired[0].Description);
        }

        [TestMethod]
        public void GetExpiredPledges_NoExpired_ReturnsEmptyList()
        {
            var lombard = CreateLombard(out var client, out var category);
            lombard.Pledges.Add(new Pledge
            {
                Client = client,
                Category = category,
                ReturnDate = DateTime.Today.AddMonths(2),
                Amount = 5000m,
                Commission = 250m
            });

            var expired = lombard.GetExpiredPledges();
            Assert.AreEqual(0, expired.Count);
        }

        // ТЕСТЫ метода GetTotalCommission

        [TestMethod]
        public void GetTotalCommission_MultiplesPledges_ReturnsSumCorrectly()
        {
            var lombard = new Lombard();
            lombard.Pledges.Add(new Pledge { Commission = 300m });
            lombard.Pledges.Add(new Pledge { Commission = 450m });
            lombard.Pledges.Add(new Pledge { Commission = 250m });

            decimal total = lombard.GetTotalCommission();

            Assert.AreEqual(1000m, total);
        }

        [TestMethod]
        public void GetTotalCommission_NoPledges_ReturnsZero()
        {
            var lombard = new Lombard();
            Assert.AreEqual(0m, lombard.GetTotalCommission());
        }
    }
}