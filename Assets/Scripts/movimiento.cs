using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class movimiento : MonoBehaviour{
    public float velocidad;  //Velocidad de movimiento del personaje
    public float fuerzasalto;  //Fuerza de salto del personaje
    public LayerMask capaSuelo;  
    private Rigidbody2D rigidbody;  //Componente Rigidbody2D para aplicar fisicas
    private BoxCollider2D boxcollider;  //Collider para detectar colisiones con el suelo
    private Animator animator;

    // Start is called before the first frame update
    private void Start(){
        rigidbody = GetComponent<Rigidbody2D>();  
        boxcollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update(){
        if(Input.GetKey("k"))SceneManager.LoadScene(1);
        bool enSuelo = EstaSuelo();  //Verifica si el personaje esta en el suelo
        ProcesarMovimiento();  //Procesa el movimiento
        ProcesarSalto(enSuelo);  //Procesa el salto
    }

    bool EstaSuelo(){
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxcollider.bounds.center, boxcollider.bounds.size, 0f, Vector2.down, 0.1f, capaSuelo);
        return raycastHit.collider != null;  //Retorna verdadero si hay colision con el suelo
    }

    void ProcesarMovimiento(){
        float inputMovimiento = Input.GetAxis("Horizontal");  //Obtiene el input horizontal (teclas A/D o flechas izquierda/derecha)
        if(inputMovimiento != 0f){
            animator.SetBool("IsRunning", true);
        }
        else{
            animator.SetBool("IsRunning", false);
        }
        rigidbody.velocity = new Vector2(inputMovimiento * velocidad, rigidbody.velocity.y);  //Aplica la velocidad horizontal
        GestionarOrientacion(inputMovimiento);  //Gestiona la orientacion del personaje basado en la direccion del movimiento
    }

    void ProcesarSalto(bool enSuelo){
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo){
            rigidbody.AddForce(Vector2.up * fuerzasalto, ForceMode2D.Impulse); //Aplica feurza para salto
            animator.SetBool("Jumping", true);
        }
        if(!enSuelo && rigidbody.velocity.y <= 0){
            animator.SetBool("Jumping", false);
        }
    }

    void GestionarOrientacion(float inputMovimiento){
        bool miraDerecha = transform.localScale.x > 0;
        if ((miraDerecha && inputMovimiento < 0) || (!miraDerecha && inputMovimiento > 0)){
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);  //Invierte la orientacion del personaje
        }
    }
}