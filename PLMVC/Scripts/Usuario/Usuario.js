function UsuarioDelete(IdUsuario, UserName) {
    $('#UserName').text(UserName)
    $('#btnEliminarUsuario').attr('href', usuarioDelete + '?IdUsuario=' + IdUsuario)

    //$ = invocar jQuery

    //# = resumo la siguiente sintaxis -> document.getElementById('btnEliminarUsuario')

    //attr = (Atributo) es un metodo
}
function DireccionDelete(IdUsuario, Calle) {
    $('#Calle').text(Calle)
    $('#btnEliminarDireccionUsuario').attr('href', usuarioDeleteDireccion + '?IdUsuario=' + IdUsuario)

    //$ = invocar jQuery

    //# = resumo la siguiente sintaxis -> document.getElementById('btnEliminarUsuario')

    //attr = (Atributo) es un metodo
}

function MostrarTexto() {
    document.getElementById("txtIdUsuario");
    document.getElementById("txtUserName");
    document.getElementById("txtNombre");
    document.getElementById("txtApellidoPaterno");
    document.getElementById("txtApellidoMaterno");
    document.getElementById("txtEmail");
    document.getElementById("txtPasswrd");
    document.getElementById("txtSexo");
    document.getElementById("txtTelefono");
    document.getElementById("txtCelular");
    document.getElementById("txtFechaNacimiento");
    document.getElementById("txtCURP");
    document.getElementById("txtIdRol");
}