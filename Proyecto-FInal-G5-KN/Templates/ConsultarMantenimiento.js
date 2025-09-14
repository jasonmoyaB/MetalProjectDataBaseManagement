$(document).ready(function () {
    $('#TablaDatosMantenimiento').DataTable({
        dom: 'Bfrtip', // botones arriba
        buttons: ['excelHtml5', 'pdfHtml5', 'csvHtml5', 'print'],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json',
        }
    });
});