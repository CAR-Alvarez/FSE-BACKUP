$(document).ready(function () {
    $('#oculto').hide();
    $("#titulo").click(function () {
        var id = 1;
        if (id === 0) {
            $('#oculto').hide();
            id = 1;
        } else {
            $('#oculto').show();
            id = 0;
        }
     
    });

    $("#EnviarDatos").click(function () {
        //   var chat = $.connection.notificacionHub;
        var Empresa = $("#Empresa").val();
        var Nombre = $("#Nombre").val();
        var Apellidos = $("#Apellidos").val();
        var Email = $("#CorreoElectronico").val();
        var Telefono = $("#Telefono").val();
        var Ciudad = $("#Ciudad").val();
        var Mensaje = $("#Mensaje").val();

        var Contactenos = {
            Empresa: Empresa,
            Nombre: Nombre,
            Apellidos: Apellidos,
            CorreoElectronico: Email,
            Telefono: Telefono,
            Ciudad: Ciudad,
            Mensaje: Mensaje 
        }  
        //  var CorreoElectronico = "@User.Identity.Name";
        //     var Titulo = "ALERTA!";
        //    var Mensaje = "Se a agregado un nuevo tiquete.";

        if (Nombre == "" || Apellidos == "" || Email == "" || Telefono == "" || Mensaje == "") {
            Swal.fire({
                title: 'INFORMACION',
                type: 'info',
                text: "HOLA, PARA PODER BRINDARLE UNA MEJOR ATENCION LLENAR LOS DATOS REQUERIDOS(*)!",
                showCloseButton: true,
                focusConfirm: false,
                confirmButtonText:
                    '<i class="fa fa-thumbs-up"></i> OK!',
                confirmButtonAriaLabel: 'OK!'

            })
                                                                                                                                                                             
        } else {

            $.ajax({
                url: 'PortalWeb/Contactenos',
                type: "POST",
                data: Contactenos,
                beforeSend: function () {
                    //mientras carga
                    swal({
                        title: 'ESPERE UN MOMENTO PORFAVOR!',
                        text: 'SE ESTA AGREGANDO SOLICITUD!',
                        onOpen: () => {
                            swal.showLoading();
                        }
                    })
                },
                success: function (result) {
                    //esto va a ser cuando se ejecuto correctamente
                    swal({
                        title: 'SU SOLICITUD SE REGISTRÓ CON ÉXITO',
                        text: "PRONTO SERA CONTACTADO POR NUESTRO PERSONAL!",
                        type: 'success',
                        showCancelButton: false,
                        allowEscapeKey: false
                    })
                    $("#Empresa").val("");
                     $("#Nombre").val("");
                    $("#Apellidos").val("");
                     $("#CorreoElectronico").val("");
                    $("#Telefono").val("");
                     $("#Ciudad").val("");
                     $("#Mensaje").val("");

                },
                error: function (result) {
                    //hay error
                    Swal.fire({
                        type: 'error',
                        title: 'OOPS...',
                        text: 'HA OCURRIDO UN ERROR! RECARGUE LA PAGINA O CONSULTE AL ADMINISTRADOR'
                    })
                    console.log(result);
                    return false;
                }
            });
        }
    });


});