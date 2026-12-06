# Análisis del diagrama de flujo con IA

DWSIM integra el Asistente de IA directamente en el flujo de trabajo de la simulación en varios puntos clave. Durante el Asistente de nueva simulación (*New Simulation Wizard*), el Asistente de IA recomienda automáticamente el paquete de propiedades termodinámico más adecuado según los compuestos que se modelan.




![Recomendaciones de IA para el paquete de propiedades.](images/screens100/a2.png)

*Recomendaciones de IA para el paquete de propiedades.*



En cualquier diagrama de flujo abierto, los botones **Obtener análisis** (*Get Insights*) y **Solucionar problemas** (*Troubleshoot*) de la barra de herramientas envían el estado completo del diagrama de flujo al Asistente y muestran un análisis estructurado en un visor Markdown; el primero se centra en las oportunidades de optimización, y el segundo en el diagnóstico de problemas de convergencia o de configuración.




![Análisis de IA del diagrama de flujo actual.](images/screens100/a4.png)

*Análisis de IA del diagrama de flujo actual.*



Ambas acciones también están disponibles para operaciones unitarias individuales si se hace clic con el botón derecho en el lienzo del PFD. Además, si hace clic con el botón derecho en un objeto específico y selecciona **Obtener análisis**, se produce un análisis dirigido a esa operación unitaria o corriente en particular. Todas estas funciones requieren que el servidor del Asistente de DWSIM (*DWSIM Assistant*) esté en ejecución y que haya al menos un backend de LLM configurado.




![Análisis de IA de la operación unitaria actual.](images/screens100/14.png)

*Análisis de IA de la operación unitaria actual.*



