<%@ Page Title="" Language="C#" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="nuevaventa.aspx.cs" Inherits="SistemaLiga.Vistas.facturacion.nuevaventa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        :root {
            --factura-borde: #dee2e6;
            --factura-suave: #f8f9fa;
            --factura-acento: #0d6efd;
        }

        .factura-hoja {
            max-width: 1100px;
            margin: 0 auto;
            border-radius: .75rem;
            overflow: hidden;
            box-shadow: 0 .5rem 1.5rem rgba(0, 0, 0, .08);
        }

        .factura-encabezado {
            background: linear-gradient(135deg, #0d6efd 0%, #0a3d91 100%);
            color: #fff;
            padding: 1.5rem 2rem;
        }

        .factura-encabezado h3 {
            font-weight: 700;
            letter-spacing: .5px;
        }

        .factura-numero {
            background: rgba(255, 255, 255, .15);
            border: 1px solid rgba(255, 255, 255, .35);
            border-radius: .5rem;
            padding: .75rem 1rem;
            text-align: right;
        }

        .factura-numero .etiqueta {
            font-size: .7rem;
            text-transform: uppercase;
            letter-spacing: 1px;
            opacity: .85;
        }

        .factura-numero .valor {
            font-size: 1.25rem;
            font-weight: 700;
            font-family: Consolas, "Courier New", monospace;
        }

        .factura-bloque {
            border: 1px solid var(--factura-borde);
            border-radius: .5rem;
            padding: 1rem 1.25rem;
            height: 100%;
        }

        .factura-bloque .titulo {
            font-size: .75rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 1px;
            color: var(--factura-acento);
            margin-bottom: .75rem;
            border-bottom: 2px solid var(--factura-acento);
            padding-bottom: .35rem;
            display: inline-block;
        }

        .dato-fila {
            display: flex;
            justify-content: space-between;
            gap: 1rem;
            padding: .2rem 0;
            font-size: .9rem;
        }

        .dato-fila .dato-etiqueta {
            color: #6c757d;
            font-weight: 600;
            white-space: nowrap;
        }

        .dato-fila .dato-valor {
            text-align: right;
            word-break: break-word;
        }

        .cai-codigo {
            font-family: Consolas, "Courier New", monospace;
            font-size: .85rem;
            background: var(--factura-suave);
            border: 1px dashed #adb5bd;
            border-radius: .35rem;
            padding: .35rem .5rem;
            word-break: break-all;
        }

        .tabla-factura thead th {
            background: #212529;
            color: #fff;
            font-size: .75rem;
            text-transform: uppercase;
            letter-spacing: .5px;
            white-space: nowrap;
        }

        .tabla-factura tbody td {
            vertical-align: middle;
        }

        .tabla-factura input.cantidad {
            width: 80px;
            text-align: center;
        }

        .totales-caja {
            background: var(--factura-suave);
            border: 1px solid var(--factura-borde);
            border-radius: .5rem;
            padding: 1rem 1.25rem;
        }

        .totales-caja .fila {
            display: flex;
            justify-content: space-between;
            padding: .3rem 0;
            font-size: .95rem;
        }

        .totales-caja .fila.total {
            border-top: 2px solid #212529;
            margin-top: .5rem;
            padding-top: .75rem;
            font-size: 1.3rem;
            font-weight: 700;
            color: var(--factura-acento);
        }

        .estado-cai {
            font-size: .75rem;
        }

        @media print {
            .no-imprimir, .app-header, .app-sidebar, .app-footer {
                display: none !important;
            }

            .factura-hoja {
                box-shadow: none;
                max-width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContenedorPrincipal" runat="server">

    <!--== ENCABEZADO DE LA VISTA ==-->
    <div class="app-content-header no-imprimir">
        <div class="container-fluid">
            <div class="row mb-3">
                <div class="col-md-6">
                    <h2 class="m-2">
                        <i class="bi bi-receipt"></i>
                        NUEVA VENTA
                    </h2>
                </div>
                <div class="col-md-6">
                    <div class="float-md-end">
                        <a href="ventas.aspx" class="btn btn-secondary m-2">
                            <i class="bi bi-arrow-left-circle"></i>
                            <strong>VOLVER</strong>
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--== CONTENIDO DE LA VISTA ==-->
    <section class="content">
        <div class="container-fluid">
            <asp:Literal ID="litMensaje" runat="server" />

            <div class="card factura-hoja">

                <!--== CABECERA DE LA FACTURA ==-->
                <div class="factura-encabezado">
                    <div class="row align-items-center">
                        <div class="col-md-7">
                            <h3 class="mb-1">
                                <i class="bi bi-trophy"></i>
                                SISTEMA LIGA
                            </h3>
                            <div class="small opacity-75">
                                RTN: 0000-0000-000000<br />
                                San Pedro Sula, Cortés, Honduras<br />
                                Tel: 0000-0000 &nbsp;|&nbsp; correo@empresa.com
                            </div>
                        </div>
                        <div class="col-md-5 mt-3 mt-md-0">
                            <div class="factura-numero">
                                <div class="etiqueta">Factura No.</div>
                                <div class="valor" id="lblNumeroFactura">---</div>
                                <div class="etiqueta mt-2">Fecha de emisión</div>
                                <div class="valor" id="lblFecha">---</div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card-body p-4">

                    <!--== CAI + CLIENTE ==-->
                    <div class="row g-3 mb-4">

                        <!-- BLOQUE CAI -->
                        <div class="col-lg-6">
                            <div class="factura-bloque">
                                <div class="titulo"><i class="bi bi-patch-check"></i>CAI (Código de Autorización de Impresión)</div>

                                <label for="selCai" class="form-label small fw-bold">SELECCIONE EL CAI:</label>
                                <select id="selCai" name="selCai" class="form-select mb-3" onchange="cargarCai()">
                                    <option value="">-- SELECCIONE UN CAI --</option>
                                    <!-- REEMPLAZAR por los CAI de la base de datos -->
                                    <option value="1"
                                        data-cai="A1B2C3-D4E5F6-A7B8C9-D0E1F2-A3B4C5-D6"
                                        data-rango-inicial="000-001-01-00000001"
                                        data-rango-final="000-001-01-00000500"
                                        data-actual="000-001-01-00000015"
                                        data-limite="2026-12-31">CAI #1 - Vence 31/12/2026</option>
                                    <option value="2"
                                        data-cai="F6E5D4-C3B2A1-F9E8D7-C6B5A4-F3E2D1-C0"
                                        data-rango-inicial="000-001-01-00000501"
                                        data-rango-final="000-001-01-00001000"
                                        data-actual="000-001-01-00000501"
                                        data-limite="2025-06-30">CAI #2 - Vence 30/06/2025</option>
                                </select>

                                <div class="dato-fila">
                                    <span class="dato-etiqueta">CAI:</span>
                                    <span class="dato-valor cai-codigo" id="lblCai">---</span>
                                </div>
                                <div class="dato-fila">
                                    <span class="dato-etiqueta">Rango autorizado:</span>
                                    <span class="dato-valor" id="lblRango">---</span>
                                </div>
                                <div class="dato-fila">
                                    <span class="dato-etiqueta">Fecha límite de emisión:</span>
                                    <span class="dato-valor">
                                        <span id="lblLimite">---</span>
                                        <span id="badgeCai" class="badge estado-cai ms-1"></span>
                                    </span>
                                </div>
                            </div>
                        </div>

                        <!-- BLOQUE CLIENTE -->
                        <div class="col-lg-6">
                            <div class="factura-bloque">
                                <div class="titulo"><i class="bi bi-person-vcard"></i>Datos del cliente</div>

                                <label for="selCliente" class="form-label small fw-bold">SELECCIONE EL CLIENTE:</label>
                                <select id="selCliente" name="selCliente" class="form-select mb-3" onchange="cargarCliente()">
                                    <option value="">-- SELECCIONE UN CLIENTE --</option>
                                    <!-- REEMPLAZAR por los clientes de la base de datos -->
                                    <option value="1"
                                        data-nombre="Juan Pérez"
                                        data-dni="0501-1990-00123"
                                        data-rtn="05011990001230"
                                        data-telefono="9999-0000"
                                        data-direccion="Col. Los Andes, San Pedro Sula">Juan Pérez</option>
                                    <option value="2"
                                        data-nombre="María López"
                                        data-dni="0801-1985-04567"
                                        data-rtn="08011985045670"
                                        data-telefono="8888-1111"
                                        data-direccion="Barrio Guamilito, San Pedro Sula">María López</option>
                                </select>

                                <div class="dato-fila">
                                    <span class="dato-etiqueta">Nombre:</span>
                                    <span class="dato-valor" id="lblClienteNombre">---</span>
                                </div>
                                <div class="dato-fila">
                                    <span class="dato-etiqueta">DNI:</span>
                                    <span class="dato-valor" id="lblClienteDni">---</span>
                                </div>
                                <div class="dato-fila">
                                    <span class="dato-etiqueta">RTN:</span>
                                    <span class="dato-valor" id="lblClienteRtn">---</span>
                                </div>
                                <div class="dato-fila">
                                    <span class="dato-etiqueta">Teléfono:</span>
                                    <span class="dato-valor" id="lblClienteTelefono">---</span>
                                </div>
                                <div class="dato-fila">
                                    <span class="dato-etiqueta">Dirección:</span>
                                    <span class="dato-valor" id="lblClienteDireccion">---</span>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!--== AGREGAR PRODUCTO ==-->
                    <div class="factura-bloque mb-4 no-imprimir">
                        <div class="titulo"><i class="bi bi-box-seam"></i>Agregar producto</div>
                        <div class="row g-3 align-items-end">
                            <div class="col-md-6">
                                <label for="selProducto" class="form-label small fw-bold">PRODUCTO:</label>
                                <select id="selProducto" class="form-select">
                                    <option value="">-- SELECCIONE UN PRODUCTO --</option>
                                    <!-- REEMPLAZAR por los productos de la base de datos -->
                                    <option value="1" data-codigo="P-001" data-nombre="Balón de fútbol No. 5" data-precio="450.00" data-gravado="1">Balón de fútbol No. 5 — L 450.00</option>
                                    <option value="2" data-codigo="P-002" data-nombre="Uniforme completo" data-precio="850.00" data-gravado="1">Uniforme completo — L 850.00</option>
                                    <option value="3" data-codigo="P-003" data-nombre="Inscripción de equipo" data-precio="1500.00" data-gravado="0">Inscripción de equipo — L 1,500.00 (exento)</option>
                                </select>
                            </div>
                            <div class="col-md-2">
                                <label for="txtCantidadProducto" class="form-label small fw-bold">CANTIDAD:</label>
                                <input type="number" id="txtCantidadProducto" class="form-control" min="1" value="1" />
                            </div>
                            <div class="col-md-4">
                                <button type="button" class="btn btn-primary w-100" onclick="agregarProducto()">
                                    <i class="bi bi-plus-circle"></i>
                                    <strong>AGREGAR A LA FACTURA</strong>
                                </button>
                            </div>
                        </div>
                    </div>

                    <!--== DETALLE DE LA FACTURA ==-->
                    <div class="table-responsive mb-4">
                        <table class="table table-bordered table-hover tabla-factura mb-0">
                            <thead>
                                <tr>
                                    <th style="width: 50px">#</th>
                                    <th>CÓDIGO</th>
                                    <th>DESCRIPCIÓN</th>
                                    <th class="text-center">CANTIDAD</th>
                                    <th class="text-end">PRECIO UNIT.</th>
                                    <th class="text-end">TOTAL</th>
                                    <th class="no-imprimir text-center" style="width: 70px">QUITAR</th>
                                </tr>
                            </thead>
                            <tbody id="detalleFactura">
                                <tr>
                                    <td colspan="7" class="text-center text-muted py-4">
                                        <i class="bi bi-cart-x fs-3 d-block"></i>
                                        Aún no hay productos en la factura.
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>

                    <!--== PAGO Y TOTALES ==-->
                    <div class="row g-3">
                        <div class="col-lg-7">
                            <div class="factura-bloque">
                                <div class="titulo"><i class="bi bi-credit-card"></i>Pago y observaciones</div>
                                <div class="row g-3">
                                    <div class="col-md-6">
                                        <label for="selFormaPago" class="form-label small fw-bold">FORMA DE PAGO:</label>
                                        <select id="selFormaPago" name="selFormaPago" class="form-select">
                                            <option value="EFECTIVO">EFECTIVO</option>
                                            <option value="TARJETA">TARJETA</option>
                                            <option value="TRANSFERENCIA">TRANSFERENCIA</option>
                                            <option value="CHEQUE">CHEQUE</option>
                                        </select>
                                    </div>
                                    <div class="col-md-6">
                                        <label for="txtDescuento" class="form-label small fw-bold">DESCUENTO (%):</label>
                                        <input type="number" id="txtDescuento" name="txtDescuento" class="form-control" min="0" max="100" value="0" oninput="calcularTotales()" />
                                    </div>
                                    <div class="col-12">
                                        <label for="txtObservaciones" class="form-label small fw-bold">OBSERVACIONES:</label>
                                        <textarea id="txtObservaciones" name="txtObservaciones" class="form-control" rows="3" maxlength="250" placeholder="NOTAS DE LA VENTA (OPCIONAL)"></textarea>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-lg-5">
                            <div class="totales-caja">
                                <div class="fila"><span>Subtotal</span><span id="lblSubtotal">L 0.00</span></div>
                                <div class="fila"><span>Descuento</span><span id="lblDescuento">L 0.00</span></div>
                                <div class="fila"><span>Importe exento</span><span id="lblExento">L 0.00</span></div>
                                <div class="fila"><span>Importe gravado 15%</span><span id="lblGravado">L 0.00</span></div>
                                <div class="fila"><span>ISV 15%</span><span id="lblIsv">L 0.00</span></div>
                                <div class="fila total"><span>TOTAL A PAGAR</span><span id="lblTotal">L 0.00</span></div>
                            </div>
                        </div>
                    </div>

                    <!-- CAMPOS OCULTOS PARA ENVIAR AL SERVIDOR -->
                    <asp:HiddenField ID="hfDetalle" runat="server" />
                </div>

                <!--== PIE / ACCIONES ==-->
                <div class="card-footer d-flex flex-wrap justify-content-between align-items-center gap-2 no-imprimir">
                    <small class="text-muted">
                        <i class="bi bi-info-circle"></i>
                        Original: Cliente &nbsp;|&nbsp; Copia: Obligado Tributario Emisor
                    </small>
                    <div>
                        <button type="button" class="btn btn-danger" onclick="limpiarFactura()">
                            <i class="bi bi-x-circle"></i>
                            CANCELAR
                        </button>
                        <button type="button" class="btn btn-secondary" onclick="window.print()">
                            <i class="bi bi-printer"></i>
                            IMPRIMIR
                        </button>
                        <asp:LinkButton ID="btnGuardarVenta" runat="server" CssClass="btn btn-success" OnClientClick="return prepararEnvio();">
                            <i class="bi bi-floppy"></i>
                            GUARDAR VENTA
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <script>
        var TASA_ISV = 0.15;
        var detalle = [];

        function dinero(valor) {
            return 'L ' + valor.toLocaleString('es-HN', {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            });
        }

        function texto(id, valor) {
            document.getElementById(id).textContent = valor || '---';
        }

        /* ===== FECHA ===== */
        function mostrarFecha() {
            var hoy = new Date();
            texto('lblFecha', hoy.toLocaleDateString('es-HN', {
                day: '2-digit', month: '2-digit', year: 'numeric'
            }));
        }

        /* ===== CAI ===== */
        function cargarCai() {
            var sel = document.getElementById('selCai');
            var opt = sel.options[sel.selectedIndex];
            var badge = document.getElementById('badgeCai');

            badge.textContent = '';
            badge.className = 'badge estado-cai ms-1';

            if (!sel.value) {
                texto('lblCai', '');
                texto('lblRango', '');
                texto('lblLimite', '');
                texto('lblNumeroFactura', '');
                return;
            }

            texto('lblCai', opt.getAttribute('data-cai'));
            texto('lblRango',
                opt.getAttribute('data-rango-inicial') + ' al ' + opt.getAttribute('data-rango-final'));
            texto('lblNumeroFactura', opt.getAttribute('data-actual'));

            var limite = new Date(opt.getAttribute('data-limite') + 'T23:59:59');
            texto('lblLimite', limite.toLocaleDateString('es-HN', {
                day: '2-digit', month: '2-digit', year: 'numeric'
            }));

            if (limite < new Date()) {
                badge.textContent = 'VENCIDO';
                badge.classList.add('bg-danger');
            } else {
                badge.textContent = 'VIGENTE';
                badge.classList.add('bg-success');
            }
        }

        /* ===== CLIENTE ===== */
        function cargarCliente() {
            var sel = document.getElementById('selCliente');
            var opt = sel.options[sel.selectedIndex];

            if (!sel.value) {
                ['lblClienteNombre', 'lblClienteDni', 'lblClienteRtn',
                    'lblClienteTelefono', 'lblClienteDireccion'].forEach(function (id) {
                        texto(id, '');
                    });
                return;
            }

            texto('lblClienteNombre', opt.getAttribute('data-nombre'));
            texto('lblClienteDni', opt.getAttribute('data-dni'));
            texto('lblClienteRtn', opt.getAttribute('data-rtn'));
            texto('lblClienteTelefono', opt.getAttribute('data-telefono'));
            texto('lblClienteDireccion', opt.getAttribute('data-direccion'));
        }

        /* ===== PRODUCTOS ===== */
        function agregarProducto() {
            var sel = document.getElementById('selProducto');
            var cantidad = parseInt(document.getElementById('txtCantidadProducto').value, 10);

            if (!sel.value) {
                alert('Seleccione un producto.');
                return;
            }
            if (isNaN(cantidad) || cantidad < 1) {
                alert('La cantidad debe ser mayor a 0.');
                return;
            }

            var opt = sel.options[sel.selectedIndex];
            var idProducto = parseInt(sel.value, 10);

            var existente = detalle.find(function (d) { return d.id === idProducto; });
            if (existente) {
                existente.cantidad += cantidad;
            } else {
                detalle.push({
                    id: idProducto,
                    codigo: opt.getAttribute('data-codigo'),
                    nombre: opt.getAttribute('data-nombre'),
                    precio: parseFloat(opt.getAttribute('data-precio')),
                    gravado: opt.getAttribute('data-gravado') === '1',
                    cantidad: cantidad
                });
            }

            sel.value = '';
            document.getElementById('txtCantidadProducto').value = 1;
            dibujarDetalle();
        }

        function cambiarCantidad(indice, valor) {
            var cantidad = parseInt(valor, 10);
            if (isNaN(cantidad) || cantidad < 1) {
                cantidad = 1;
            }
            detalle[indice].cantidad = cantidad;
            dibujarDetalle();
        }

        function quitarProducto(indice) {
            detalle.splice(indice, 1);
            dibujarDetalle();
        }

        function dibujarDetalle() {
            var tbody = document.getElementById('detalleFactura');
            tbody.replaceChildren();

            if (detalle.length === 0) {
                var filaVacia = document.createElement('tr');
                var celdaVacia = document.createElement('td');
                celdaVacia.colSpan = 7;
                celdaVacia.className = 'text-center text-muted py-4';
                celdaVacia.textContent = 'Aún no hay productos en la factura.';
                filaVacia.appendChild(celdaVacia);
                tbody.appendChild(filaVacia);
                calcularTotales();
                return;
            }

            detalle.forEach(function (item, i) {
                var fila = document.createElement('tr');

                var celdaNum = document.createElement('td');
                celdaNum.textContent = i + 1;

                var celdaCodigo = document.createElement('td');
                celdaCodigo.textContent = item.codigo;

                var celdaNombre = document.createElement('td');
                celdaNombre.textContent = item.nombre + (item.gravado ? '' : ' (EXENTO)');

                var celdaCantidad = document.createElement('td');
                celdaCantidad.className = 'text-center';
                var inputCantidad = document.createElement('input');
                inputCantidad.type = 'number';
                inputCantidad.min = 1;
                inputCantidad.value = item.cantidad;
                inputCantidad.className = 'form-control form-control-sm cantidad d-inline-block';
                inputCantidad.addEventListener('change', function () {
                    cambiarCantidad(i, inputCantidad.value);
                });
                celdaCantidad.appendChild(inputCantidad);

                var celdaPrecio = document.createElement('td');
                celdaPrecio.className = 'text-end';
                celdaPrecio.textContent = dinero(item.precio);

                var celdaTotal = document.createElement('td');
                celdaTotal.className = 'text-end fw-bold';
                celdaTotal.textContent = dinero(item.precio * item.cantidad);

                var celdaQuitar = document.createElement('td');
                celdaQuitar.className = 'text-center no-imprimir';
                var botonQuitar = document.createElement('button');
                botonQuitar.type = 'button';
                botonQuitar.className = 'btn btn-sm btn-outline-danger';
                var icono = document.createElement('i');
                icono.className = 'bi bi-trash';
                botonQuitar.appendChild(icono);
                botonQuitar.addEventListener('click', function () {
                    quitarProducto(i);
                });
                celdaQuitar.appendChild(botonQuitar);

                fila.appendChild(celdaNum);
                fila.appendChild(celdaCodigo);
                fila.appendChild(celdaNombre);
                fila.appendChild(celdaCantidad);
                fila.appendChild(celdaPrecio);
                fila.appendChild(celdaTotal);
                fila.appendChild(celdaQuitar);
                tbody.appendChild(fila);
            });

            calcularTotales();
        }

        /* ===== TOTALES ===== */
        function calcularTotales() {
            var porcentaje = parseFloat(document.getElementById('txtDescuento').value);
            if (isNaN(porcentaje) || porcentaje < 0) { porcentaje = 0; }
            if (porcentaje > 100) { porcentaje = 100; }

            var baseGravada = 0, baseExenta = 0;
            detalle.forEach(function (item) {
                var linea = item.precio * item.cantidad;
                if (item.gravado) { baseGravada += linea; } else { baseExenta += linea; }
            });

            var subtotal = baseGravada + baseExenta;
            var descuento = subtotal * (porcentaje / 100);
            var gravadoNeto = baseGravada * (1 - porcentaje / 100);
            var exentoNeto = baseExenta * (1 - porcentaje / 100);
            var isv = gravadoNeto * TASA_ISV;
            var total = gravadoNeto + exentoNeto + isv;

            texto('lblSubtotal', dinero(subtotal));
            texto('lblDescuento', dinero(descuento));
            texto('lblExento', dinero(exentoNeto));
            texto('lblGravado', dinero(gravadoNeto));
            texto('lblIsv', dinero(isv));
            texto('lblTotal', dinero(total));
        }

        /* ===== ACCIONES ===== */
        function limpiarFactura() {
            if (detalle.length > 0 && !confirm('¿Desea cancelar la venta y limpiar todo?')) {
                return;
            }
            detalle = [];
            document.getElementById('selCai').value = '';
            document.getElementById('selCliente').value = '';
            document.getElementById('txtDescuento').value = 0;
            document.getElementById('txtObservaciones').value = '';
            cargarCai();
            cargarCliente();
            dibujarDetalle();
        }

        function prepararEnvio() {
            if (!document.getElementById('selCai').value) {
                alert('Seleccione el CAI.');
                return false;
            }
            if (document.getElementById('badgeCai').textContent === 'VENCIDO') {
                alert('El CAI seleccionado está vencido.');
                return false;
            }
            if (!document.getElementById('selCliente').value) {
                alert('Seleccione el cliente.');
                return false;
            }
            if (detalle.length === 0) {
                alert('Agregue al menos un producto.');
                return false;
            }

            document.getElementById('<%= hfDetalle.ClientID %>').value = JSON.stringify(detalle);
            return true;
        }

        document.addEventListener('DOMContentLoaded', function () {
            mostrarFecha();
            dibujarDetalle();
        });
    </script>
</asp:Content>
