using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Shared
{
    public static class Permissions
    {
        public static class Card
        {
            public const string Create = "Card.Create";        
            public const string Block = "Card.Block";
            public const string Delete = "Card.Delete";
            public const string GetAll = "Card.GetAll";
            public const string GetById = "Card.GetById";
            public const string GetCardByAccountId = "Card.GetCardByAccountId";
            public const string GetCardByUserId = "Card.GetCardByUserId";
            public const string GetCardByCardNumber = "Card.GetCardByCardNumber";
            public const string Update = "Card.Update"; 
            public const string GetMyCards = "Card.GetMyCards";
            public const string BlockMyCard = "Card.BlockMyCard";
            public const string ApproveCard = "Card.ApproveCard";
            public const string BlockCard = "Card.BlockCard";

            public static List<string> All = new()
           {
              Create,
              Block,
              Delete,
              GetAll,
              GetById,
              GetCardByAccountId,
              GetCardByUserId,
              GetCardByCardNumber,
              Update,
              GetMyCards,
              BlockMyCard,
              ApproveCard,
              BlockCard

           };
        }
        public static class BankAccount
        {
            public const string Update = "BankAccount.Update";
            public const string Create = "BankAccount.Create";
            public const string Freeze = "BankAccount.Freeze";
            public const string UnFreeze = "BankAccount.UnFreeze";
            public const string Delete = "BankAccount.Delete";
            public const string OrderCard = "BankAccount.OrderCard";
            public const string Withdraw = "BankAccount.Withdraw";
            public const string ViewOwnTransactions = "BankAccount.ViewOwnTransactions";
            public const string GetAll = "BankAccount.GetAll";
            public const string GetById = "BankAccount.GetById";
            public const string GetAllByUserId = "BankAccount.GetAllByUserId";

            public static List<string> All = new()
           {
              Create,
              Update,
              Freeze,
              UnFreeze,
              Delete,
              Withdraw,
              OrderCard,
              ViewOwnTransactions,
           };
        }
        public static class Role
        {
            public const string Create = "Role.Create";
            public const string Update = "Role.Update";
            public const string Delete = "Role.Delete";
            public const string GetAllPermissions = "Role.GetAllPermissions";
            public const string GetAllRoles = "Role.GetAllRoles";
            public static List<string> All = new()
            {
                Create,
                Update,
                Delete,
                GetAllPermissions,
                GetAllRoles
            };
        }
        public static class User
        {
            public const string Create = "User.Create";
            public const string ResetPassword = "User.ResetPassword";
            public const string GetAll = "User.GetAll";
            public const string GetById = "User.GetById";
            public static List<string> All = new()
            {
                Create,
                ResetPassword,
                GetAll,
                GetById
            };
        }
        public static class Transaction
        {
            public const string Create = "Transaction.Create";
            public const string GetAll = "Transaction.GetAll";
            public const string GetById = "Transaction.GetById";
            public const string GetByCardId = "Transaction.GetByCardId";
            public const string GetByAccountId = "Transaction.GetByAccountId";
            public const string GetByUserId = "Transaction.GetByUserId";
            public const string GetMyTransactionsByCardId = "Transaction.GetMyTransactionsByCardId";
            public const string GetMyTransactionsByAccountId = "Transaction.GetMyTransactionsByAccountId";
            public const string TransferAccountToAccount = "Transaction.TransferAccountToAccount";
            public const string TransferCardToCard = "Transaction.TransferCardToCard";
            public const string CardWithdraw = "Transaction.CardWithdraw";
            public const string DepositToBankAccount = "Transaction.DepositToBankAccount";
            public const string DepositToCard = "Transaction.DepositToCard";



            public static List<string> All = new()
            {
                Create,
                GetAll,
                GetById,
                GetByCardId,
                GetByAccountId,
                GetByUserId,
                GetMyTransactionsByCardId,
                GetMyTransactionsByAccountId,
                TransferAccountToAccount,
                TransferCardToCard,
                CardWithdraw,
                DepositToBankAccount,
                DepositToCard


            };

        }
        public static class Credit
        {
            public const string Delete = "Credit.Delete";
            public const string Update = "Credit.Update";
            public const string Create = "Credit.Create";
            public const string MyCredits = "Credit.MyCredits";
            public const string GetAll = "Credit.GetAll";
            public const string GetById = "Credit.GetById";
            public const string GetByUserId = "Credit.GetByUserId";

            public static List<string> All = new()
            {
                Create,
                GetAll,
                GetById,
                GetByUserId,
                Delete,
                MyCredits,

                Update



            };
        }
        public static class Trade
        {
            public const string GetMyTrades = "Trade.GetMyTrades";
            public const string GetAllTrades = "Trade.GetAllTrades";
            public const string GetTradeById = "Trade.GetTradeById";
            public const string Delete = "Trade.Delete";
            public static List<string> All = new()
            {
                GetMyTrades,
                GetAllTrades,
                GetTradeById,
                Delete
            };

        }
        public static class DepositAccount
        {
            public const string CreateDeposit = "DepositAccount.CreateDeposit";
            public const string WithdrawDeposit = "DepositAccount.WithdrawDeposit";
            public const string GetAllDeposits = "DepositAccount.GetAllDeposits";
            public const string GetDepositById = "DepositAccount.GetDepositById";
            public const string GetDepositsByUserId = "DepositAccount.GetDepositsByUserId";
            public static List<string> All = new()
            {
                CreateDeposit,
                WithdrawDeposit,
                GetAllDeposits,
                GetDepositById,
                GetDepositsByUserId
            };


        }
    }
}
