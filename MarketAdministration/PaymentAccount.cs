using System;

namespace MarketAdministration
{
    internal class PaymentAccount
    {
        PaymentAccount(int money)
        {
            Money = money;
        }

        public int Money { get; private set; } 

        public void AddMoneyToAccount(int addedMoney)
        {
            Money += addedMoney;
        }

        public void RemoveMoneyFromAccount(int removedMoney)
        {
            Money -= removedMoney;
        }
    }
}
