# DnD_MR_XDStudios

Clase virtual Entidad
    -> values: 
        · vida (cuando la vida se baje, se pone la animación de daño)
        · (private) id 
        · GameObject/prefab del asset
        · audio
        · anim       
        ## No se pone daño lo decice el dm y dice la vida que le queda

    -> herede mosntruos individuales y players

Clase Player (Hereda de Entidad)
-> values:
    · int level (Lo cambia el DM)

Clase Enemies (Hereda de Entidad)
    ## Ningun valor extra del enemigo

Classe virtual UI
    --> values:
        · Configuración volumen

Classe UI DM (Herede de UI)
    --> values:
        · pdf (será imagenes) solo ver DM  -------------------------------------------> Decisión final: pasar imagenes ya que estas tienen numero de secuencia
        · Mapa, + info
Classe UI Players normales (Herede de UI)
    --> values:
        · Mapa, -info
        · level


Scene Game
· GameObject Tablero
· Mesa
· Environtment