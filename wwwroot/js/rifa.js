const botones = document.querySelectorAll(".numero-btn");

const lista = document.getElementById("listaNumeros");
const cantidad = document.getElementById("cantidadSeleccionados");
const total = document.getElementById("valorTotal");

const btnLimpiar = document.getElementById("btnLimpiar");

const btnAzar1 = document.getElementById("btnAzar1");
const btnAzar2 = document.getElementById("btnAzar2");
const btnAzar3 = document.getElementById("btnAzar3");
const btnAzar5 = document.getElementById("btnAzar5");

const txtBuscarNumero = document.getElementById("txtBuscarNumero");
const btnBuscarNumero = document.getElementById("btnBuscarNumero");

const btnReservar = document.getElementById("btnReservar");
const btnEnviarWhatsapp = document.getElementById("btnEnviarWhatsapp");

const modalNumeros = document.getElementById("modalNumeros");
const modalTotal = document.getElementById("modalTotal");

const nombreCliente = document.getElementById("nombreCliente");
const celularCliente = document.getElementById("celularCliente");

//=====================================
// OBTENER VALOR DE LA BOLETA
//=====================================

const textoValor = document
    .getElementById("valorBoleta")
    .innerText
    .trim();

console.log("Texto recibido:", textoValor);

// Elimina todo lo que no sea número
const valorBoleta = parseInt(
    textoValor.replace(/\D/g, "")
);

console.log("Valor convertido:", valorBoleta);

let seleccionados = [];

//=====================================
// ACTUALIZAR PANTALLA
//=====================================

function actualizarPantalla() {

    cantidad.innerText = seleccionados.length;

    total.innerText =
        "$" + (seleccionados.length * valorBoleta).toLocaleString("es-CO");

    if (seleccionados.length === 0) {

        lista.innerText = "Ninguno seleccionado";

    } else {

        lista.innerText = seleccionados.join(" - ");

    }

}

//=====================================
// SELECCIONAR NÚMEROS
//=====================================

botones.forEach(boton => {

    boton.addEventListener("click", function () {

        const numero = this.dataset.numero;

        if (seleccionados.includes(numero)) {

            seleccionados = seleccionados.filter(n => n !== numero);

            this.classList.remove("seleccionado");

        } else {

            seleccionados.push(numero);

            this.classList.add("seleccionado");

        }

        actualizarPantalla();

    });

});

//=====================================
// LIMPIAR
//=====================================

btnLimpiar.addEventListener("click", () => {

    seleccionados = [];

    botones.forEach(b => b.classList.remove("seleccionado"));

    actualizarPantalla();

});

//=====================================
// ELEGIR AL AZAR
//=====================================

function escogerAlAzar(cantidadNumeros) {

    seleccionados = [];

    botones.forEach(b => b.classList.remove("seleccionado"));

    let disponibles = [];

    botones.forEach(b => {
        disponibles.push(b.dataset.numero);
    });

    for (let i = 0; i < cantidadNumeros && disponibles.length > 0; i++) {

        const indice = Math.floor(Math.random() * disponibles.length);

        const numero = disponibles[indice];

        disponibles.splice(indice, 1);

        seleccionados.push(numero);

    }

    botones.forEach(b => {

        if (seleccionados.includes(b.dataset.numero)) {

            b.classList.add("seleccionado");

        }

    });

    actualizarPantalla();

}

btnAzar1.addEventListener("click", () => escogerAlAzar(1));
btnAzar2.addEventListener("click", () => escogerAlAzar(2));
btnAzar3.addEventListener("click", () => escogerAlAzar(3));
btnAzar5.addEventListener("click", () => escogerAlAzar(5));

//=====================================
// ABRIR MODAL
//=====================================

btnReservar.addEventListener("click", function () {

    if (seleccionados.length === 0) {

        alert("Primero debes seleccionar uno o más números.");

        return;

    }

    modalNumeros.innerText = seleccionados.join(" - ");

    modalTotal.innerText =
        "$" + (seleccionados.length * valorBoleta).toLocaleString("es-CO");

    const modal = new bootstrap.Modal(
        document.getElementById("modalReserva")
    );

    modal.show();

});

//=====================================
// ENVIAR RESERVA
//=====================================

btnEnviarWhatsapp.addEventListener("click", async function () {

    const nombre = nombreCliente.value.trim();
    const celular = celularCliente.value.trim();

    if (nombre === "") {

        alert("Ingrese su nombre.");
        return;

    }

    if (celular === "") {

        alert("Ingrese su celular.");
        return;

    }

    try {

        const respuesta = await fetch("/api/Reserva", {

            method: "POST",

            headers: {
                "Content-Type": "application/json"
            },

            body: JSON.stringify({

                nombre: nombre,
                celular: celular,
                numeros: seleccionados

            })

        });

        if (!respuesta.ok) {

            const error = await respuesta.text();

            alert(error);

            console.error(error);

            return;

        }

        // Obtener mensaje y medios de pago
        const respuestaMensaje = await fetch("/api/MensajeWhatsapp");
        const config = await respuestaMensaje.json();

        let mensaje = config.mensaje;

        mensaje = mensaje.replace(
            "{NUMEROS}",
            seleccionados.join(" - ")
        );

        mensaje = mensaje.replace(
            "{TOTAL}",
            "$" + (seleccionados.length * valorBoleta).toLocaleString("es-CO")
        );

        mensaje += `

👤 Nombre: ${nombre}
📱 Celular: ${celular}

💳 MEDIOS DE PAGO

`;

config.mediosPago.forEach(medio => {

    mensaje += `${medio.tipo}: ${medio.numero}\n`;

});

if (config.mediosPago.length > 0) {

    mensaje += `\nTitular: ${config.mediosPago[0].titular}`;
}

mensaje += `

✅ Confirmar pago por este chat`;
        
alert(mensaje);
        window.open(
            "https://wa.me/?text=" + encodeURIComponent(mensaje),
            "_blank"
        );

        location.reload();

    }
    catch (error) {

        console.error(error);

        alert("Ocurrió un error al guardar la reserva.");

    }

});

//=====================================
// BUSCAR NÚMERO
//=====================================

btnBuscarNumero.addEventListener("click", function () {

    let numero = txtBuscarNumero.value.trim();

    if (numero === "") {

        alert("Ingrese un número.");

        return;

    }

    numero = numero.padStart(2, "0");

    const boton = document.querySelector(
        '.numero-btn[data-numero="' + numero + '"]'
    );

    if (!boton) {

        alert("Ese número ya fue vendido o no está disponible.");

        return;

    }

    if (seleccionados.includes(numero)) {

        alert("Ese número ya está seleccionado.");

        return;

    }

    seleccionados.push(numero);

    boton.classList.add("seleccionado");

    actualizarPantalla();

    txtBuscarNumero.value = "";

});

//=====================================
// INICIALIZAR
//=====================================

actualizarPantalla();