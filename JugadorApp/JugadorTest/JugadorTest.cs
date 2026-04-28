using JugadorApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace JugadorTest
{
    [TestClass]
    public class JugadorTest
    {
        // Test 1
        [TestMethod]
        public void CrearJugador_ConNombreAsh_NombreEsAsh()
        {
            Jugador jugador = new Jugador("Ash");
            Assert.AreEqual("Ash", jugador.Nombre);
        }

        // Test 2
        [TestMethod]
        public void AnyadirOro_Cantidad50_OroEs50()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AnyadirOro(50);
            Assert.AreEqual(50, jugador.Oro, 0.001);
        }

        // Test 3
        [TestMethod]
        public void QuitarVida_Cantidad20_VidaEs80()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.QuitarVida(20);
            Assert.AreEqual(80, jugador.Vida);
        }

        // Test 4
        [TestMethod]
        public void CrearJugador_NpcInicialmenteFalse()
        {
            Jugador jugador = new Jugador("Ash");
            Assert.IsFalse(jugador.Npc);
        }

        // Test 5
        [TestMethod]
        public void AsignarNPC_NpcEsTrue()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AsignarNPC();
            Assert.IsTrue(jugador.Npc);
        }

        // Test 6
        [TestMethod]
        public void DesasignarNPC_DespuesDeAsignar_NpcEsFalse()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AsignarNPC();
            jugador.DesasignarNPC();
            Assert.IsFalse(jugador.Npc);
        }

        // Test 7
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarOro_MasDelDisponible_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.QuitarOro(100);
        }

        // Test 8
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarResistencia_SinResistencia_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.QuitarResistencia();
            jugador.QuitarResistencia();
            jugador.QuitarResistencia();
            jugador.QuitarResistencia();
            jugador.QuitarResistencia();
            jugador.QuitarResistencia();
        }

        // Test 9
        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CambiarNombre_ANull_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.CambiarNombre(null);
        }

        // Test 10
        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CrearJugador_ConNombreNull_LanzaExcepcion()
        {
            Jugador jugador = new Jugador(null);
        }

        // Test 11
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void AnyadirResistencia_SiEsNPC_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AsignarNPC();
            jugador.AnyadirResistencia();
        }
    }
}
