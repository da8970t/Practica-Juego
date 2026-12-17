using UnityEngine;

namespace RPG
{
    public static class DatosCombate
    {
        // Enemigo del próximo combate (valores por defecto = Drakula de la Clase 2)
        public static string NombreEnemigo = "Drakula Oscuro";
        public static int AtaqueEnemigo = 20;
        public static int VidaEnemigo = 110;

        // Control del jefe visible en el mapa
        public static bool PeleandoContraJefe = false;
        public static bool JefeDerrotado = false;

        // Posición del Mago en el mapa antes de entrar al combate
        public static bool HayPosicionGuardada = false;
        public static Vector3 PosicionJugador;

        // Reinicia los datos cada vez que presionas Play en el editor
        // (NO se ejecuta al cambiar entre las escenas Mundo y Combate)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReiniciarAlDarPlay()
        {
            NombreEnemigo = "Drakula Oscuro";
            AtaqueEnemigo = 20;
            VidaEnemigo = 110;
            PeleandoContraJefe = false;
            JefeDerrotado = false;
            HayPosicionGuardada = false;
        }

        public static void PrepararCombate(string nombre, int ataque, int vida, bool esJefe, Vector3 posicionJugador)
        {
            NombreEnemigo = nombre;
            AtaqueEnemigo = ataque;
            VidaEnemigo = vida;
            PeleandoContraJefe = esJefe;
            PosicionJugador = posicionJugador;
            HayPosicionGuardada = true;
        }

        public static void RegistrarVictoria()
        {
            if (PeleandoContraJefe)
            {
                JefeDerrotado = true;
            }
        }
    }
}