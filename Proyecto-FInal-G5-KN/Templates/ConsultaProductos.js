$(document).ready(function () {
    $('#TablaDatos').DataTable({
        dom: 'Bfrtip', // botones arriba
        buttons: ['excelHtml5', 'pdfHtml5', 'csvHtml5', 'print'],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json',
        }
    });
});

$(document).ready(function () {
    $('#TablaDatosDetalleCarrito').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json',
        },
        paging: true,     // paginación
        searching: true,  // buscador (es true por defecto)
        info: true        // info de registros
    });
});
