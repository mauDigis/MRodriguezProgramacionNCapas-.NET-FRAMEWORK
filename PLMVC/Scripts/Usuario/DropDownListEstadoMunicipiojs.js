$(document).ready(function () { //Lee mi DOM

    //Obtengo el valor de mi DropDownEstado
    $("#ddlEstado").change(function () {

        if ($("#ddlEstado").val() != ""){
            $.ajax({
                type: 'GET',  //Especifico el tipo de peticion
                url: 'MunicipioGetByIdEstado', //Especifico mi controlador y mi JsonResult
                dataType: 'json', //Especifico el tipo de dato
                data: { IdEstado: $("#ddlEstado").val() }, //Guardo el valor de mi Ddl en IdEstado
                success: function (municipios) {
                    //$("#ddlMunicipio").append('<option value="0" >' + 'Seleccione un municipio' + '</option>');
                    $.each(municipios.Objects, function (i, municipios) {
                        $("#ddlMunicipio").append('<option value="'
                            + municipios.IdMunicipio + '">'
                            + municipios.Nombre + '</option>');
                    }); //Foreach para iterar los objetos
                },
                error: function (ex) {
                    alert('Failed. ' + ex);
                }// Success y Error es un IF
            });
        }//ajax
        else
        {
            //Limpio el valor de mis dropdowns

            $("#ddlMunicipio").empty(); 
            $("#ddlMunicipio").append('<option value="0" >' + 'Seleccione un municipio' + '</option>');

            $("#ddlColonia").empty();
            $("#ddlColonia").append('<option value="0" >' + 'Seleccione una colonia' + '</option>');
        }
    }); //Onchange
    $("#ddlMunicipio").change(function () {

        $("#ddlColonia").empty(); //Limpio el valor del DropDownColonia cada que se cambie el valor del ddlMunicipio

        $.ajax({
            type: 'GET',  //Especifico el tipo de peticion
            url: 'ColoniaGetByIdMunicipio', //Especifico mi controlador y mi JsonResult
            dataType: 'json', //Especifico el tipo de dato
            data: { IdMunicipio: $("#ddlMunicipio").val() }, //Guardo el valor de mi Ddl en IdMunicipio
            success: function (colonias) {
                $("#ddlColonia").append('<option value="0" >' + 'Seleccione una colonia' + '</option>');
                $.each(colonias.Objects, function (i, colonias) {
                    $("#ddlColonia").append('<option value="'
                        + colonias.IdColonia + '">'
                        + colonias.Nombre + '</option>');
                }); //Foreach para iterar los objetos
            },
            error: function (ex) {
                alert('Failed. ' + ex);
            }// Success y Error es un IF
        }); //ajax
    });

}); //ready