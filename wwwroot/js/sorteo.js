const btnBuscar = document.getElementById("btnBuscarGanadores");
const numero = document.getElementById("numeroLoteria");
const resultado = document.getElementById("resultadoGanadores");
const btnGuardar = document.getElementById("btnGuardarSorteo");

//=======================================
// BUSCAR GANADORES
//=======================================

btnBuscar.addEventListener("click", async () => {

    let valor = numero.value.trim();

    if (valor.length != 4) {

        alert("Debe ingresar un número de 4 cifras.");

        return;

    }

    try {

        const respuesta = await fetch("/Ganadores/Buscar/" + valor);

        if (!respuesta.ok) {

            alert("No fue posible buscar los ganadores.");

            return;

        }

        const datos = await respuesta.json();

        resultado.innerHTML = "";

        datos.forEach(g => {

            resultado.innerHTML += `

            <div class="card mb-3">

                <div class="card-header bg-warning">

                    <strong>${g.premio}</strong>

                </div>

                <div class="card-body">

                    <p><strong>Número:</strong> ${g.numero}</p>

                    <p><strong>Nombre:</strong> ${g.nombre}</p>

                    <p><strong>Celular:</strong> ${g.celular}</p>

                    <p><strong>Premio:</strong> $${g.valorPremio.toLocaleString()}</p>

                </div>

            </div>

            `;

        });

        btnGuardar.disabled = false;

    }
    catch {

        alert("Ocurrió un error.");

    }

});

//=======================================
// GUARDAR SORTEO
//=======================================

btnGuardar.addEventListener("click", async () => {

    let valor = numero.value.trim();

    if (valor.length != 4) {

        alert("Ingrese primero el número ganador.");

        return;

    }

    if (!confirm("¿Desea guardar este sorteo?")) {

        return;

    }

    try {

        const respuesta = await fetch("/Ganadores/GuardarSorteo", {

            method: "POST",

            headers: {

                "Content-Type": "application/json"

            },

            body: JSON.stringify(valor)

        });

        if (!respuesta.ok) {

            alert("No fue posible guardar el sorteo.");

            return;

        }

        alert("✅ Sorteo guardado correctamente.");

        location.reload();

    }
    catch {

        alert("Ocurrió un error al guardar.");

    }

});