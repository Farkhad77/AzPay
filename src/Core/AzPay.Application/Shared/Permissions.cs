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
            public const string Update = "Card.Update";
            public const string Block = "Card.Block";
            public const string Delete = "Card.Delete";
            public const string GetAll = "Card.GetAll";
            public const string GetById = "Card.GetById";
            public const string GetCardByAccountId = "Card.GetCardByAccountId";
           

            public static List<string> All = new()
           {
              Create,
              Update,
              Block,
              Delete,
              GetAll,
              GetById,
              GetCardByAccountId
              
           };
        }
        public static class BankAccount
        {
            public const string Create = "BankAccount.Create";
            public const string Block = "BankAccount.Block";
            public const string Delete = "BankAccount.Delete";
            public const string SendMoney = "Card.SendMoney";
            public const string GetAll = "Card.GetAll";
            public const string GetById = "Card.GetById";
            public const string GetAllByUserId = "Card.GetAllByUserId";

            public static List<string> All = new()
           {
              Create,
              Block,
              Delete,
              SendMoney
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
            public const string Transfer = "Transaction.Transfer";
            public const string Transactions = "Transaction.Transactions";

            public static List<string> All = new()
            {
                Create,
                GetAll,
                GetById,
                GetByCardId,
                GetByAccountId,
                GetByUserId,
                Transfer,
                Transactions
            };
        }


    }
}
