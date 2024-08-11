function ActualizaNombreLabelU() {
    var fullpath = document.getElementById('archivo').value;
    var filename = fullpath.replace(/^.*[\\/]/, '');
    document.getElementById('uploadLabel').innerHTML = filename;
}
function OnRegistrarViaticos() {

    var form = $('#__AjaxAntiForgeryForm');
    var token = $('input[name="__RequestVerificationToken"]', form).val();
    // Datos que quieres enviar al servidor
    let data = new FormData();

    let oficio = document.getElementById('oficio').value;
    let monto = document.getElementById('monto').value;
    let descripcion = document.getElementById('descripcion').value;
    let fechaInicio = document.getElementById('fechaInicio').value;
    let fechaRecepcion = document.getElementById('fechaRecepcion').value;
    let destino = document.getElementById('destino').value;
    let archivo = document.getElementById('customFileLang').value;

    var DTODatosViaticos = {};
    DTODatosViaticos.Oficio = parseInt(oficio);
    DTODatosViaticos.Monto = parseFloat(monto);
    DTODatosViaticos.Descripcion = descripcion;
    DTODatosViaticos.FechaInicio = fechaInicio;
    DTODatosViaticos.FechaRecepcion = fechaRecepcion;
    DTODatosViaticos.Destino = destino;
    DTODatosViaticos.Archivo = archivo;

    data.set("datos", JSON.stringify(DTODatosViaticos))
    data.set("__RequestVerificationToken", token)

    // Realizar la solicitud AJAX
    $.ajax({
        method: "POST",
        url: "/Registro/RegistrarViaticos", 
        data: data, 
        processData: false,
        contentType: false,
        success: function (response) {
            // Manejar la respuesta del servidor
            console.log("Datos guardados correctamente");
        },
        error: function (xhr, status, error) {
            // Manejar errores
            console.error("Error al guardar los datos: " + error);
        }
    });
}

function OnFileUpload() {
    var formData = new FormData(this);
    $.ajax({
        url: '/Home/Upload',
        type: 'POST',
        data: formData,
        success: function (response) {
            $('#message').html(response);
            $('#fileInput').val('');
        },
        cache: false,
        contentType: false,
        processData: false
    });
}