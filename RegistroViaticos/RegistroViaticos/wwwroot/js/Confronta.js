$(document).ready(function () {
    // Manejar cambios en los filtros de columna
    $('#oficioFilter, #montoSolicitadoFilter, #montoComprobadoFilter, #montoReintegradoFilter, #montoRecuperadoFilter, #montoFaltanteFilter, #estadoFilter').keyup(function () {
        applyFilters();
    });

    // Manejar cambios en los selectores de operadores de comparación
    $('#montoSolicitadoFilterOp, #montoComprobadoFilterOp, #montoReintegradoFilterOp, #montoRecuperadoFilterOp, #montoFaltanteFilterOp').change(function () {
        applyFilters();
    });

    function applyFilters() {
        var oficio = $('#oficioFilter').val().toLowerCase();
        var montoSolicitadoOp = $('#montoSolicitadoFilterOp').val();
        var montoSolicitado = $('#montoSolicitadoFilter').val();
        var montoComprobadoOp = $('#montoComprobadoFilterOp').val();
        var montoComprobado = $('#montoComprobadoFilter').val();
        var montoReintegradoOp = $('#montoReintegradoFilterOp').val();
        var montoReintegrado = $('#montoReintegradoFilter').val();
        var montoRecuperadoOp = $('#montoRecuperadoFilterOp').val();
        var montoRecuperado = $('#montoRecuperadoFilter').val();
        var montoFaltanteOp = $('#montoFaltanteFilterOp').val();
        var montoFaltante = $('#montoFaltanteFilter').val();
        var estado = $('#estadoFilter').val().toLowerCase();

        $('#datosTable tbody tr').each(function () {
            var row = $(this);
            var showRow = true;

            if (oficio && row.find('td:eq(0)').text().toLowerCase().indexOf(oficio) === -1) {
                showRow = false;
            }

            if (montoSolicitadoOp && montoSolicitado) {
                var value = parseFloat(accounting.unformat(row.find('td:eq(1)').text()));
                switch (montoSolicitadoOp) {
                    case 'eq': if (value !== parseFloat(montoSolicitado)) showRow = false; break;
                    case 'lt': if (!(value < parseFloat(montoSolicitado))) showRow = false; break;
                    case 'gt': if (!(value > parseFloat(montoSolicitado))) showRow = false; break;
                }
            }

            if (montoComprobadoOp && montoComprobado) {
                var value = parseFloat(accounting.unformat(row.find('td:eq(2)').text()));
                switch (montoComprobadoOp) {
                    case 'eq': if (value !== parseFloat(montoComprobado)) showRow = false; break;
                    case 'lt': if (!(value < parseFloat(montoComprobado))) showRow = false; break;
                    case 'gt': if (!(value > parseFloat(montoComprobado))) showRow = false; break;
                }
            }

            if (montoReintegradoOp && montoReintegrado) {
                var value = parseFloat(accounting.unformat(row.find('td:eq(3)').text()));
                switch (montoReintegradoOp) {
                    case 'eq': if (value !== parseFloat(montoReintegrado)) showRow = false; break;
                    case 'lt': if (!(value < parseFloat(montoReintegrado))) showRow = false; break;
                    case 'gt': if (!(value > parseFloat(montoReintegrado))) showRow = false; break;
                }
            }

            if (montoRecuperadoOp && montoRecuperado) {
                var value = parseFloat(accounting.unformat(row.find('td:eq(4)').text()));
                switch (montoRecuperadoOp) {
                    case 'eq': if (value !== parseFloat(montoRecuperado)) showRow = false; break;
                    case 'lt': if (!(value < parseFloat(montoRecuperado))) showRow = false; break;
                    case 'gt': if (!(value > parseFloat(montoRecuperado))) showRow = false; break;
                }
            }

            if (montoFaltanteOp && montoFaltante) {
                var value = parseFloat(accounting.unformat(row.find('td:eq(5)').text()));
                switch (montoFaltanteOp) {
                    case 'eq': if (value !== parseFloat(montoFaltante)) showRow = false; break;
                    case 'lt': if (!(value < parseFloat(montoFaltante))) showRow = false; break;
                    case 'gt': if (!(value > parseFloat(montoFaltante))) showRow = false; break;
                }
            }

            if (estado && row.find('td:eq(6)').text().toLowerCase().indexOf(estado) !== 0) {
                showRow = false;
            }

            showRow ? row.show() : row.hide();
        });
    }
});