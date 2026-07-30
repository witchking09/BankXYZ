using BankXYZ.Models;
using System;
using System.Linq;

namespace BankXYZ.Data
{
    public static class DbInitializer
    {
        public static void Initialize(BankContext context)
        {
            context.Database.EnsureCreated();

            // Look for any users.
            if (context.Users.Any())
            {
                return;   // DB has been seeded
            }

            var users = new User[]
            {
            new User{firstname="Carson",lastname="Alexander",password = "12345"},
            new User{firstname="Meredith",lastname="Alonso",password = "12345"},
            new User{firstname="Arturo",lastname="Anand",password = "12345"},
            new User{firstname="Gytis",lastname="Barzdukas",password = "12345"},
            new User{firstname="Yan",lastname="Li",password = "12345"},
            new User{firstname="Peggy",lastname="Justice",password = "12345"},
            new User{firstname="Laura",lastname="Norman",password = "12345"},
            new User{firstname="Nino",lastname="Olivetto",password = "12345"}
            };
            foreach (User u in users)
            {
                context.Users.Add(u);
            }
            context.SaveChanges();

            var accounts = new Account[]
            {
            new Account{account_name="Savings",ownerID=1,balance=5000},
            new Account{account_name="Savings",ownerID=2,balance=7000},
            new Account{account_name="Savings",ownerID=3,balance=10000},
            new Account{account_name="Savings",ownerID=4,balance=20000},
            new Account{account_name="Savings",ownerID=5,balance=10000},
            new Account{account_name="Savings",ownerID=6,balance=3000},
            new Account{account_name="Savings",ownerID=7,balance=4000}
            };
            foreach (Account a in accounts)
            {
                context.Accounts.Add(a);
            }
            context.SaveChanges();

            var transactions = new Transaction[]
            {
            new Transaction{transactionID=1,senderID=1,receiverID=5,amount=200},
            new Transaction{transactionID=3,senderID=1,receiverID=1,amount=100},
            new Transaction{transactionID=2,senderID=5,receiverID=2,amount=400},
            new Transaction{transactionID=5,senderID=3,receiverID=3,amount=300},
            new Transaction{transactionID=7,senderID=7,receiverID=2,amount=50},
            new Transaction{transactionID=5,senderID=1,receiverID=1,amount=60},
            new Transaction{transactionID=1,senderID=3,receiverID=4,amount=70},
            new Transaction{transactionID=2,senderID=1,receiverID=2,amount=80}

            };
            foreach (Transaction t in transactions)
            {
                context.Transactions.Add(t);
            }
            context.SaveChanges();
        }
    }
}