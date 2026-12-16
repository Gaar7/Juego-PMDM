# Juego-PMDM

\--------------------------------

##### Estilo artístico:

* Juego en vista de águila.
* Pixel art de 32x32 con pixel snapping
* Cámara fija

##### 

##### Requisitos para el producto mínimo viable:

* Mecánica que introduzca una constante de viento que varíe en fuerza y dirección cada cierto tiempo. Y afecte tanto al jugador como al enemigo.
* Sistema de vidas que se reducen según el jugador o el enemigo vaya recibiendo cañonazos.
* Movimiento en base a los ejes X e Y.
* Voleas de cañones que se disparan desde las bandas del barco (jugador y enemigos), con previsualización de trayectoria previa al disparo para el jugador. Los cañones disparan proyectiles individuales, que al impactar en el objetivo, reducirán la vida por un punto.
* Los cañones del jugador contarán con un ángulo de disparo sobre el costado del mismo de unos 30-45º. Los del enemigo solo podrán disparar en ángulo recto.
* Spawn constante y aleatorio de enemigos desde fuera del mapa. Una vez entren, no podrán salir. El jugador debe sobrevivir todo el tiempo posible. Y al morir, se mostrará la puntuación que ha conseguido destruyendo enemigos.
* El movimiento de los enemigos será semi aleatorio. Tratarán de evitar chocarse entre sí, e intentarán mantener una línea de disparo con el jugador.



##### Opcionales:

* Los enemigos podrán soltar botín al ser derrotados, este botín podrá ser recogido por el jugador para regenerar salud.
* Una vez se baje de cierta cantidad de vida. Los barcos enemigos elegirán entre intentar huir del jugador, o tratar de embestirle, con una posibilidad de 80%-20% respectivamente.
* Modificar la cámara para que siga al jugador por el mapa si este se acerca al borde la pantalla.
* Añadir diferentes tipos de enemigos. Con velocidad, daño y vida distintas.
* Movimiento del jugador asistido por otra mecánica de recogida y arriado de velas, que le permitirá reducir o aumentar la velocidad respectivamente.
