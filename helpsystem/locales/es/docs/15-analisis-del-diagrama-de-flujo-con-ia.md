# Análisis del diagrama de flujo con IA

DWSIM integra el Asistente de IA (*AI Assistant*) directamente en el flujo de trabajo de la simulación en varios puntos clave. Cuando el Asistente está instalado, el asistente Nueva simulación (*New Simulation*) puede pedirle un diagrama de flujo inicial del proceso elegido, o una simulación completa construida a partir de una descripción del proceso (Sección [Asistente Nueva simulación](06-simulacion.md#sec:new-simulation-wizard)).

En cualquier diagrama de flujo abierto, los botones **Obtener análisis** (*Get Insights*) y **Solucionar problemas** (*Troubleshoot*) de la barra de herramientas envían el estado completo del diagrama de flujo al Asistente y muestran un análisis estructurado en un visor Markdown; el primero se centra en las oportunidades de optimización, y el segundo en el diagnóstico de problemas de convergencia o de configuración.




![Análisis de IA del diagrama de flujo actual.](images/screens100/a4.png)

*Análisis de IA del diagrama de flujo actual.*



Ambas acciones también están disponibles para operaciones unitarias individuales si se hace clic con el botón derecho en el lienzo del PFD. Además, si hace clic con el botón derecho en un objeto específico y selecciona **Obtener análisis**, se produce un análisis dirigido a esa operación unitaria o corriente en particular. Todas estas funciones requieren que el servidor del Asistente de DWSIM (*DWSIM Assistant*) esté en ejecución y que haya al menos un backend de LLM configurado.




![Análisis de IA de la operación unitaria actual.](images/screens100/14.png)

*Análisis de IA de la operación unitaria actual.*



