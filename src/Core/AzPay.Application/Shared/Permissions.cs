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
            public const string Create = "Card.Create";  //card order edende olur , menasi yoxdu       
            public const string Block = "Card.Block";//ok
            public const string Delete = "Card.Delete";//ok
            public const string GetAll = "Card.GetAll";//ok
            public const string GetById = "Card.GetById";//ok
            public const string GetCardByAccountId = "Card.GetCardByAccountId";//ok
            public const string GetCardByUserId = "Card.GetCardByUserId";//ok
            public const string GetCardByCardNumber = "Card.GetCardByCardNumber";//ok
            public const string Update = "Card.Update"; //ok , pincode deyismek ucundu ancaq
            public const string GetMyCards = "Card.GetMyCards";//ok
            public const string BlockMyCard = "Card.BlockMyCard";//ok
            public const string ApproveCard = "Card.ApproveCard";//ok
            public const string BlockCard = "Card.BlockCard";//ok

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
            public const string Create = "BankAccount.Create";//ok
            public const string Freeze = "BankAccount.Freeze";//ok
            public const string UnFreeze = "BankAccount.UnFreeze";//ok
            public const string Delete = "BankAccount.Delete";//ok
            public const string OrderCard = "BankAccount.OrderCard";//ok
            public const string Withdraw = "BankAccount.Withdraw";//ok
            public const string ViewOwnTransactions = "BankAccount.ViewOwnTransactions";//ok
            public const string GetAll = "BankAccount.GetAll";//ok
            public const string GetById = "BankAccount.GetById";//ok
            public const string GetAllByUserId = "BankAccount.GetAllByUserId";//ok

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
            public const string Create = "Role.Create";//ok
            public const string Update = "Role.Update";//ok
            public const string Delete = "Role.Delete";//ok
            public const string GetAllPermissions = "Role.GetAllPermissions";//ok
            public const string GetAllRoles = "Role.GetAllRoles";//ok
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
            public const string Create = "User.Create";//ok
            public const string ResetPassword = "User.ResetPassword";
            public const string GetAll = "User.GetAll";//ok
            public const string GetById = "User.GetById";//ok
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
            public const string GetAll = "Transaction.GetAll";//ok
            public const string GetById = "Transaction.GetById";//ok
            public const string GetByCardId = "Transaction.GetByCardId";//ok
            public const string GetByAccountId = "Transaction.GetByAccountId";//ok
            public const string GetByUserId = "Transaction.GetByUserId";//ok
            public const string GetMyTransactionsByCardId = "Transaction.GetMyTransactionsByCardId";//ok
            public const string GetMyTransactionsByAccountId = "Transaction.GetMyTransactionsByAccountId";//ok
            public const string TransferAccountToAccount = "Transaction.TransferAccountToAccount";//ok
            public const string TransferCardToCard = "Transaction.TransferCardToCard";//ok
            public const string CardWithdraw = "Transaction.CardWithdraw";//ok
            public const string DepositToBankAccount = "Transaction.DepositToBankAccount";//ok
            public const string DepositToCard = "Transaction.DepositToCard";//ok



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
            public const string Delete = "Credit.Delete";//ok
            public const string Update = "Credit.Update";//ok
            public const string Create = "Credit.Create";
            public const string MyCredits = "Credit.MyCredits";
            public const string GetAll = "Credit.GetAll";//ok
            public const string GetById = "Credit.GetById";//ok
            public const string GetByUserId = "Credit.GetByUserId";//ok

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
