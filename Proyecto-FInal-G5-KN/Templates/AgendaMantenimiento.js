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
        events: '/MantenimientoMaquinaria/ObtenerEventosMantenimiento',  
        eventDidMount: function (info) {
            info.el.title = info.event.extendedProps.description;
        }
    });

    calendar.render();
});