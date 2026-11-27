# API_RECUPERATORIO_PNT1
API_RECUPERATORIO_PNT1

# Sistema de Gestión de Pistas y Torneos de Atletismo (PNT1)

## Presentación del Proyecto
Esta aplicación web tiene como objetivo digitalizar y centralizar la administración de centros de atletismo, pistas deportivas y competencias. 
Permite gestionar de forma ágil la disponibilidad de los carriles para entrenamientos diarios, organizar torneos oficiales por sede y llevar 
el registro de atletas, entrenadores e inscripciones con sus respectivas marcas.

El sistema está diseñado bajo el patrón arquitectónico **MVC (Modelo-Vista-Controlador)**, garantizando una estructura ordenada, escalable y 
fácil de mantener.

## Tecnologías utilizadas
- **Framework:** ASP.NET Core MVC (.NET 8)
- **ORM:** Entity Framework Core (Code First + Migraciones)
- **Base de Datos:** SQL Server

## Entidades del Modelo (8 tablas)
1. **Sede:** Complejos deportivos y estadios.
2. **Pista:** Pistas pertenecientes a cada sede, con longitud y cantidad de carriles.
3. **Disciplina:** Pruebas atléticas (velocidad, fondo, saltos, lanzamientos).
4. **Atleta:** Deportistas registrados.
5. **Entrenador:** Profesionales a cargo de los turnos de entrenamiento.
6. **Torneo:** Competencias organizadas en una sede.
7. **Inscripcion:** Registro de atletas en disciplinas de un torneo, dorsal, carril y marca.
8. **ReservaPista:** Turnos de entrenamiento asignados a pistas, atletas y entrenadores.
