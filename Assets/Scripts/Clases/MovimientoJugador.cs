using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using RPG;

[RequireComponent(typeof(SpriteRenderer))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private Grid grid;
    [SerializeField] private float velocidad = 4f;

    [Header("Sprites por dirección (4 frames por fila de MagoOverworld)")]
    [SerializeField] private Sprite[] spritesAbajo;     // MagoOverworld_0 a _3
    [SerializeField] private Sprite[] spritesIzquierda; // MagoOverworld_4 a _7
    [SerializeField] private Sprite[] spritesDerecha;   // MagoOverworld_8 a _11
    [SerializeField] private Sprite[] spritesArriba;    // MagoOverworld_12 a _15

    [Header("Tilemaps")]
    [SerializeField] private Tilemap obstaculos;
    [SerializeField] private Tilemap hierba;

    [Header("Encuentros")]
    [SerializeField] private TransicionCombate transicion;
    [SerializeField, Range(0f, 1f)] private float probabilidadEnHierba = 0.1f;

    private SpriteRenderer spriteRenderer;
    private Sprite[] framesActuales;
    private int indicePaso = 1; // alterna entre el frame 1 (pie izq.) y el 3 (pie der.)
    private bool moviendose;
    private bool enEncuentro;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        framesActuales = spritesAbajo;
    }

    private void Start()
    {
        // Si volvemos de un combate, reaparecemos donde estábamos
        if (DatosCombate.HayPosicionGuardada)
        {
            transform.position = DatosCombate.PosicionJugador;
        }

        // Centrar al Mago exactamente en su casilla
        transform.position = grid.GetCellCenterWorld(grid.WorldToCell(transform.position));
        MostrarFrame(0);
    }

    private void Update()
    {
        if (moviendose || enEncuentro || Keyboard.current == null) return;

        Vector3Int direccion = LeerDireccion();
        if (direccion == Vector3Int.zero) return;

        // Girar siempre hacia la dirección pulsada
        ActualizarDireccion(direccion);

        Vector3Int celdaDestino = grid.WorldToCell(transform.position) + direccion;
        Vector3 destino = grid.GetCellCenterWorld(celdaDestino);

        // 1. ¿Hay un enemigo visible en la casilla destino?
        Collider2D otro = Physics2D.OverlapPoint(destino);
        if (otro != null && otro.TryGetComponent(out EncuentroEnemigo enemigo))
        {
            IniciarEncuentro(enemigo.Nombre, enemigo.Ataque, enemigo.Vida, true);
            return;
        }

        // 2. ¿Hay un obstáculo?
        if (obstaculos != null && obstaculos.HasTile(celdaDestino)) return;

        // 3. Casilla libre: caminar con animación
        StartCoroutine(MoverA(destino, celdaDestino));
    }

    private Vector3Int LeerDireccion()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado.upArrowKey.isPressed || teclado.wKey.isPressed) return Vector3Int.up;
        if (teclado.downArrowKey.isPressed || teclado.sKey.isPressed) return Vector3Int.down;
        if (teclado.leftArrowKey.isPressed || teclado.aKey.isPressed) return Vector3Int.left;
        if (teclado.rightArrowKey.isPressed || teclado.dKey.isPressed) return Vector3Int.right;
        return Vector3Int.zero;
    }

    private void ActualizarDireccion(Vector3Int direccion)
    {
        if (direccion == Vector3Int.down) framesActuales = spritesAbajo;
        else if (direccion == Vector3Int.left) framesActuales = spritesIzquierda;
        else if (direccion == Vector3Int.right) framesActuales = spritesDerecha;
        else if (direccion == Vector3Int.up) framesActuales = spritesArriba;

        MostrarFrame(0);
    }

    private void MostrarFrame(int indice)
    {
        if (spriteRenderer != null && framesActuales != null && indice < framesActuales.Length && framesActuales[indice] != null)
        {
            spriteRenderer.sprite = framesActuales[indice];
        }
    }

    private IEnumerator MoverA(Vector3 destino, Vector3Int celda)
    {
        moviendose = true;

        // Alternar entre el frame 1 (pie izquierdo) y el 3 (pie derecho) en cada casilla
        indicePaso = (indicePaso == 1) ? 3 : 1;

        Vector3 inicio = transform.position;
        float distanciaTotal = Vector3.Distance(inicio, destino);

        while ((transform.position - destino).sqrMagnitude > 0.0001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

            // Durante el primer 65 % del paso muestra el pie adelantado; al final vuelve a postura neutra
            float progreso = distanciaTotal > 0f ? Vector3.Distance(inicio, transform.position) / distanciaTotal : 1f;
            MostrarFrame(progreso < 0.65f ? indicePaso : 0);

            yield return null;
        }

        transform.position = destino;
        MostrarFrame(0);
        moviendose = false;

        // 4. Encuentro aleatorio en hierba alta
        if (hierba != null && hierba.HasTile(celda) && Random.value < probabilidadEnHierba)
        {
            IniciarEncuentro("Murciélago Salvaje", 12, 60, false);
        }
    }

    private void IniciarEncuentro(string nombre, int ataque, int vida, bool esJefe)
    {
        enEncuentro = true;
        DatosCombate.PrepararCombate(nombre, ataque, vida, esJefe, transform.position);
        transicion.IniciarCombate();
    }
}