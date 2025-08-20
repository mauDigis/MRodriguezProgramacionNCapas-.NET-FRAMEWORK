function PrevisualizarImagen(event) {
    var output = document.getElementById('imgUsuario'); //Obtiene mi imagen de mi id="imgUsuario"
    output.src = URL.createObjectURL(event.target.files[0]);
    output.onload = function () {
        URL.revokeObjectURL(output.src) // free memory
    }
}
