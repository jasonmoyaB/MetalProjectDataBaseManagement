$(document).ready(function () {
    var calendarEl = document.getElementById('calendar');

    var calendar = new FullCalendar.Calendar(calendarEl, {
        initialView: 'dayGridMonth',
        locale: 'es',
        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridMonth,timeGridWeek,timeGridDay'
        },
        events: '/Empleado/ObtenerEventosTareas',

        eventDidMount: function (info) {
            info.el.title = info.event.extendedProps.description;

            if (info.event.extendedProps.estado === true) {
                // Completado
                info.el.style.backgroundColor = "#198754"; // verde
                info.el.style.color = "white";
            } else {
                // Pendiente
                info.el.style.backgroundColor = "#ffc107"; // amarillo
                info.el.style.color = "black";
            }

            info.el.style.borderRadius = "5px";
            info.el.style.padding = "2px 5px";
            info.el.style.fontWeight = "bold";
        }
    });

    calendar.render();
});