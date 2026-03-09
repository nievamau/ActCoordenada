body
{
    setTimeout("location.reload()", 30000);
}

function Registrar() {
    var vec_ids = new Array();
    var contador = 0;

    if (mygrid.getRowsNum() != 0) {
        for (i = 0; i < mygrid.getRowsNum(); i++) {
            if (mygrid.cells(i + 1, 0).getValue() == 1) {
                vec_ids[contador] = mygrid.cells(i + 1, 1).getValue();
                contador++;
            }
        }

        if (contador >= 1) {
            document.getElementById('txt_Ids').value = vec_ids.join(',');
            var btn = document.getElementById('btn_Redirige');
            btn.click();
        }
        else {
            alert('No hay elementos selccionados.');
        }
    }
    else {
        alert('No hay elementos selccionados.');
    }
}