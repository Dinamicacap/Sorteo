// ======================================
// MÓDULO COBROS
// ======================================

const modalCobros = new bootstrap.Modal(
    document.getElementById("modalCobros")
);

const mcNombre = document.getElementById("mcNombre");
const mcCelular = document.getElementById("mcCelular");
const mcReservas = document.getElementById("mcReservas");

document.querySelectorAll(".btnCobros").forEach(btn => {

    btn.addEventListener("click", async function () {

        const id = this.dataset.id;

        try {

            const respuesta = await fetch("/Clientes/ObtenerCobro?id=" + id);

            if (!respuesta.ok) {

                alert("No fue posible obtener la información del cliente.");

                return;

            }

            const datos = await respuesta.json();

            mcNombre.innerText = datos.nombre;

            mcCelular.innerText = datos.celular;

            let html = "";

            html += `
                <div class="mb-3">

                    <strong>Números reservados</strong>

                    <ul class="list-group mt-2">
            `;

            datos.numeros.forEach(n => {

                html += `
                    <li class="list-group-item">
                        🎟 ${n}
                    </li>
                `;

            });

            html += `
                    </ul>

                </div>

                <hr>

                <p><strong>Cantidad:</strong> ${datos.cantidad}</p>

                <p><strong>Valor boleta:</strong> $${datos.valorBoleta.toLocaleString()}</p>

                <h5 class="text-success">

                    Total a pagar:
                    $${datos.total.toLocaleString()}

                </h5>
            `;

            mcReservas.innerHTML = html;

            modalCobros.show();

        }
        catch (error) {

            console.error(error);

            alert("Ocurrió un error al consultar el cliente.");

        }

    });

});