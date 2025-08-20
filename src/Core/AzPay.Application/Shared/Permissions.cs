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
            public const string GetAll = "Card.GetAll";//ok
            public const string GetById = "Card.GetById";//ok
            public const string GetCardByAccountId = "Card.GetCardByAccountId";//ok
            public const string GetCardByUserId = "Card.GetCardByUserId";//ok
            public const string GetCardByCardNumber = "Card.GetCardByCardNumber";
            public const string Update = "Card.Update";
            public const string GetMyCards = "Card.GetMyCards";//ok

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
              GetMyCards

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
            
            

            public static List<string> All = new()
            {
                Create,              
                GetAll,
                GetById,
                GetByCardId,
                GetByAccountId,
                GetByUserId,
              
              
            };
        }


    }
}
