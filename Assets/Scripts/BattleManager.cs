using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using RPG;

public class BattleManager : MonoBehaviour
{
    [Header("Panel Jugador (Estadísticas divididas)")]
    [SerializeField] private TMPro.TMP_Text txtNombreJugador;
    [SerializeField] private TMPro.TMP_Text txtVidaJugador;
    [SerializeField] private TMPro.TMP_Text txtManaJugador;
    [SerializeField] private TMPro.TMP_Text txtArmaJugador;

    [Header("Panel Enemigo (Estadísticas divididas)")]
    [SerializeField] private TMPro.TMP_Text txtNombreEnemigo;
    [SerializeField] private TMPro.TMP_Text txtVidaEnemigo;
    [SerializeField] private TMPro.TMP_Text txtAtaqueEnemigo;
    [SerializeField] private TMPro.TMP_Text txtArmaEnemigo;

    [Header("Paneles Inferiores y Botones")]
    [SerializeField] private TMPro.TMP_Text textoLog;
    [SerializeField] private GameObject panelHabilidades;
    [SerializeField] private Button btnAtacar;
    [SerializeField] private Button btnHabilidad;

    [Header("Textos de los 3 Botones de Habilidad (Opcional)")]
    [SerializeField] private TMPro.TMP_Text txtBtnSkill0;
    [SerializeField] private TMPro.TMP_Text txtBtnSkill1;
    [SerializeField] private TMPro.TMP_Text txtBtnSkill2;

    private Character jugador;
    private Enemy enemigo;
    private int vidaMaxJugador;
    private int vidaMaxEnemigo;

    private void Start()
    {
        Wizard mago = new Wizard("Itachi", 20, 110, 'M', 30, 70, Listelement.fire);
        mago.Skills = new Skill[]
        {
            new Skill("Llamarada Ígnea", 20, 50, SkillType.Damage),
            new Skill("Luz de Curación", 15, 35, SkillType.HealHealth),
            new Skill("Meditación Arcana", 0, 30, SkillType.RestoreMana)
        };
        mago.EquipWeapon(new SpellBook("Grimorio de las Sombras", 30, 5));
        jugador = mago;
        vidaMaxJugador = jugador.LifePoint;

        enemigo = new Enemy(DatosCombate.NombreEnemigo, DatosCombate.AtaqueEnemigo, DatosCombate.VidaEnemigo, 'M');
        enemigo.EquippedWeapon = new Sword("Espada Sombra", 22, 12);
        vidaMaxEnemigo = enemigo.LifePoint;

        if (panelHabilidades != null)
        {
            panelHabilidades.SetActive(false);
        }

        ConfigurarTextosBotonesHabilidad();
        textoLog.text = $"¡Comienza el combate contra {enemigo.NameChar}!";
        ActualizarUI();
    }

    public void AbrirPanelHabilidades()
    {
        if (CombateTerminado()) return;

        if (panelHabilidades != null)
        {
            panelHabilidades.SetActive(true);
        }
    }

    public void CerrarPanelHabilidades()
    {
        if (panelHabilidades != null)
        {
            panelHabilidades.SetActive(false);
        }
    }

    public void OnClickAtacar()
    {
        if (CombateTerminado()) return;

        CerrarPanelHabilidades();

        jugador.Attack();
        int danio = jugador.Attackpower;
        if (jugador.EquippedWeapon != null)
        {
            danio += jugador.EquippedWeapon.BaseDamage;
        }

        enemigo.TakeDamage(danio);
        textoLog.text = $"{jugador.NameChar} ataca y causa {danio} de daño.";

        TurnoEnemigo();
    }

    public void OnClickHabilidad(int index)
    {
        if (CombateTerminado()) return;

        if (jugador.Skills == null || index < 0 || index >= jugador.Skills.Length) return;

        Skill skill = jugador.Skills[index];

        if (jugador is Wizard wiz && wiz.Manna < skill.Cost)
        {
            CerrarPanelHabilidades();
            textoLog.text = $"No tienes suficiente maná para {skill.Name} (requiere {skill.Cost}).";
            return;
        }

        jugador.UseSkill(index, enemigo);
        CerrarPanelHabilidades();

        switch (skill.Type)
        {
            case SkillType.Damage:
                textoLog.text = $"{jugador.NameChar} lanza {skill.Name} y causa {skill.Power} de daño.";
                break;
            case SkillType.HealHealth:
                textoLog.text = $"{jugador.NameChar} usa {skill.Name} y recupera {skill.Power} de vida.";
                break;
            case SkillType.RestoreMana:
                textoLog.text = $"{jugador.NameChar} usa {skill.Name} y recupera {skill.Power} de maná.";
                break;
        }

        TurnoEnemigo();
    }

    private void TurnoEnemigo()
    {
        if (enemigo.LifePoint <= 0)
        {
            textoLog.text = $"¡VICTORIA! Has vencido a {enemigo.NameChar}.";
            ActualizarUI();
            DesactivarBotones();
            DatosCombate.RegistrarVictoria();
            Invoke(nameof(VolverAlMundo), 2.5f);
            return;
        }

        enemigo.Attack();
        int danio = enemigo.Attackpower + (enemigo.EquippedWeapon != null ? enemigo.EquippedWeapon.BaseDamage : 0);
        jugador.TakeDamage(danio);
        textoLog.text += $"\n{enemigo.NameChar} contraataca y hace {danio} de daño.";

        if (jugador.LifePoint <= 0)
        {
            textoLog.text = "DERROTA: Has caído en batalla...";
            DesactivarBotones();
            DatosCombate.HayPosicionGuardada = false;
            Invoke(nameof(VolverAlMundo), 2.5f);
        }

        ActualizarUI();
    }

    private void VolverAlMundo()
    {
        SceneManager.LoadScene("Mundo");
    }

    private void ActualizarUI()
    {
        if (jugador is Wizard wiz)
        {
            txtNombreJugador.text = $"{wiz.NameChar}  |  Mago ({wiz.TypeElement})";
            txtManaJugador.text = $"Maná: {wiz.Manna} / 150";
        }
        else
        {
            txtNombreJugador.text = jugador.NameChar;
            txtManaJugador.text = "Maná: N/A";
        }

        txtVidaJugador.text = $"Vida: {jugador.LifePoint} / {vidaMaxJugador}";
        string armaJug = jugador.EquippedWeapon != null
            ? $"{jugador.EquippedWeapon.Name} (+{jugador.EquippedWeapon.BaseDamage})"
            : "Sin arma";
        txtArmaJugador.text = $"ATQ: {jugador.Attackpower}  |  Arma: {armaJug}";

        txtNombreEnemigo.text = enemigo.NameChar;
        txtVidaEnemigo.text = $"Vida: {enemigo.LifePoint} / {vidaMaxEnemigo}";
        txtAtaqueEnemigo.text = $"ATQ Base: {enemigo.Attackpower}";
        string armaEne = enemigo.EquippedWeapon != null
            ? $"Arma: {enemigo.EquippedWeapon.Name} (+{enemigo.EquippedWeapon.BaseDamage} Daño)"
            : "Arma: Ninguna";
        txtArmaEnemigo.text = armaEne;
    }

    private void ConfigurarTextosBotonesHabilidad()
    {
        if (jugador.Skills == null) return;

        TMPro.TMP_Text[] textos = { txtBtnSkill0, txtBtnSkill1, txtBtnSkill2 };
        for (int i = 0; i < textos.Length && i < jugador.Skills.Length; i++)
        {
            if (textos[i] != null && jugador.Skills[i] != null)
            {
                Skill s = jugador.Skills[i];
                textos[i].text = $"{i + 1}. {s.Name}\nPoder: {s.Power}  •  Maná: {s.Cost}";
            }
        }
    }

    private void DesactivarBotones()
    {
        CerrarPanelHabilidades();
        if (btnAtacar != null) btnAtacar.interactable = false;
        if (btnHabilidad != null) btnHabilidad.interactable = false;
    }

    private bool CombateTerminado() => jugador.LifePoint <= 0 || enemigo.LifePoint <= 0;
}