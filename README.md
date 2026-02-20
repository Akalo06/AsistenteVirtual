# Asistente Virtual

**Fecha:** 20/02/2026  

## Índice
1. [Introducción](#introducción)  
2. [Justificación y Objetivos](#justificación-y-objetivos)  
3. [Descripción General del Sistema](#descripción-general-del-sistema)  
4. [Arquitectura y Tecnologías Utilizadas](#arquitectura-y-tecnologías-utilizadas)  
5. [Funcionalidades del Sistema](#funcionalidades-del-sistema)  
6. [Comandos Disponibles](#comandos-disponibles)  
7. [Seguridad y Autenticación](#seguridad-y-autenticación)  
8. [Conclusión](#conclusión)  

---

## Introducción
El Asistente Virtual es una aplicación de escritorio desarrollada en entorno .NET que integra tecnologías de **reconocimiento de voz**, **síntesis de voz** y **reconocimiento facial**.  
Su finalidad es mejorar la interacción humano-computadora mediante la automatización de tareas y la ejecución de comandos a través de la voz del usuario.

---

## Justificación y Objetivos
El proyecto surge con el objetivo de integrar distintas áreas tecnológicas dentro de una única aplicación funcional:

- Implementar **autenticación biométrica** mediante reconocimiento facial.  
- Permitir la **ejecución de aplicaciones del sistema** mediante comandos de voz.  
- Incorporar **síntesis de voz** para respuestas en tiempo real.  
- Automatizar **tareas repetitivas del sistema operativo**.  
- Diseñar una **arquitectura modular y escalable**.  

---

## Descripción General del Sistema
Al iniciar, se muestra una ventana de **autenticación facial**. Tras verificar la identidad del usuario, se habilita el módulo principal de **reconocimiento de voz**.  
El asistente permanece en **escucha activa**, interpretando comandos definidos en gramáticas personalizadas y ejecutando las acciones correspondientes.

---

## Arquitectura y Tecnologías Utilizadas

### Reconocimiento Facial
- Librería **Emgu CV** (wrapper de OpenCV para .NET)  
- Clasificadores **Haar Cascade** en formato XML  
- Algoritmo **LBPH** (Local Binary Patterns Histograms)  

### Reconocimiento de Voz
- **System.Speech.Recognition**  
- Gramáticas **SRGS personalizadas**  
- Procesamiento en tiempo real  

### Síntesis de Voz
- **System.Speech.Synthesis**  
- Uso de **voces preinstaladas** en Windows  

### Plataforma
- Lenguaje: **C#**  
- Entorno: **.NET**  
- Interfaz: **WPF**  
- Sistema Operativo: **Windows**  

---

## Funcionalidades del Sistema
- **Autenticación mediante reconocimiento facial**  
- **Reconocimiento de comandos de voz**  
- **Ejecución de aplicaciones del sistema**  
- **Síntesis de respuestas habladas**  
- **Modo dictado en tiempo real**  
- **Juegos interactivos por voz**  
- **Búsquedas automáticas en internet**  

---

## Comandos Disponibles

### Interacción básica
- `"hola"` → Saludo del asistente  
- `"cómo te llamas"` → Presentación del asistente  
- `"qué hora es"` → Muestra la hora actual  
- `"cuéntame un chiste"` → Cuenta un chiste aleatorio  

### Apertura de aplicaciones
- `"abrir bloc de notas"`  
- `"abrir calculadora"`  
- `"abrir navegador"`  
- `"abrir explorador"`  
- `"abrir paint"`  
- `"abrir cmd"`  
- `"abrir word"`  
- `"abrir excel"`  
- `"abrir correos"`  

### Juegos
- `"juguemos piedra papel tijeras"` → Juega con el asistente  
- `"juguemos al parpadeo"` → Juego basado en detección de parpadeo mediante visión artificial  

### Modo dictado
- `"modo dictado"` → Activa una ventana para dictado por voz  
- `"cerrar dictado"` → Desactiva el modo dictado  

### Búsqueda en internet
- `"buscar ..."` → Realiza una búsqueda en el navegador predeterminado  
  - Ejemplo: `"buscar inteligencia artificial"`  

### Cierre del sistema
- `"adiós"` / `"salir"` / `"cerrar programa"` → Despedida y cierre de la aplicación  

---

## Seguridad y Autenticación
El sistema implementa **autenticación biométrica** basada en reconocimiento facial.  
El modelo se entrena con imágenes registradas localmente y **solo concede acceso** cuando la coincidencia facial supera el umbral de confianza establecido.

---

## Conclusión
El Asistente Virtual integra **visión artificial y procesamiento de voz** en una única solución funcional.  
Demuestra la capacidad de **automatizar tareas**, **mejorar la interacción con el usuario** y **aplicar técnicas de reconocimiento biométrico** en una aplicación de escritorio moderna.
