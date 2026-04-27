
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using BankAccountNS;

namespace BankTest
{
    [TestClass]
    public class BankAccountTests
    {
        [TestMethod]
        // unit test code [TestMethod]
        public void Debit_WithValidAmount_UpdatesBalance()
        {
            // preparación del caso de prueba
            double beginningBalance = 11.99; double debitAmount = 4.55; double expected = 7.44;
            BankAccount account = new BankAccount("Mr. Bryan Walton", beginningBalance);
            // acción a probar
            account.Debit(debitAmount);
            // afirmación de la prueba (valor esperado Vs. Valor obtenido)
            double actual = account.Balance;
            Assert.AreEqual(expected, actual, 0.01, "Account not debited correctly");
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Debit_WhenBankAccountIsFrozen_ShouldThrowException()
        {
            // Arrange (Preparación)
            double beginningBalance = 11.99;
            double debitAmount = 10.00; // El monto no importa tanto aquí, porque la cuenta está bloqueada
            BankAccount account = new BankAccount("Mr. Bryan Walton", beginningBalance);

            account.FreezeAccount(); // <--- Aquí bloqueamos la cuenta

            // Act (Acción)
            account.Debit(debitAmount); // Esto debería lanzar la Exception
        }
    }
}
