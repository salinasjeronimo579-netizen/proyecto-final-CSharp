/* ==========================================================================
   Booker · Capa de movimiento
   Todo lo que se mueve en la interfaz vive aquí. No toca datos ni lógica:
   solo escucha el DOM que pinta Blazor y lo anima.
     1. Pasar página entre secciones (View Transitions)
     2. Reordenar listas con FLIP y despedir con un pliegue lo que se va
     3. Libros del catálogo en 3D con la luz de la vela
     4. Portada: bosque por capas, ascuas y luz del botón
     5. Login: la tapa se abre y la hoja se pasa al entrar
     6. Chispas que siguen al puntero
   ========================================================================== */

(() => {
    "use strict";

    const reducirMovimiento = matchMedia("(prefers-reduced-motion: reduce)");
    const punteroFino = matchMedia("(hover: hover) and (pointer: fine)");
    const EASE_OUT = "cubic-bezier(0.23, 1, 0.32, 1)";
    const EASE_IN_OUT = "cubic-bezier(0.77, 0, 0.175, 1)";
    const EASE_HOJA = "cubic-bezier(0.4, 0, 0.15, 1)";
    const DURACION_HOJA = 420;
    const CURVA_FILO = 22;
    const raiz = document.documentElement;
    let pasadaActual = null;
    let navegadoEn = -Infinity;

    const sinMovimiento = () => reducirMovimiento.matches;

    if ("startViewTransition" in document) {
        raiz.classList.add("booker-vt");
    }

    // Tras la primera carga, las entradas de página las hace la transición
    addEventListener("load", () => {
        setTimeout(() => raiz.classList.add("booker-cargado"), 1500);
    });

    /* ----------------------------------------------------------------------
       1. Pasar página
       Se captura la página vieja ANTES de que Blazor navegue: el clic se
       intercepta, se abre la transición y dentro se llama a Blazor.navigateTo.
       ---------------------------------------------------------------------- */

    function esperarPaginaNueva() {
        return new Promise((resolver) => {
            const contenido = document.getElementById("contenido");

            if (!contenido) {
                resolver();
                return;
            }

            const limite = setTimeout(terminar, 900);
            const observador = new MutationObserver(terminar);

            // Sin requestAnimationFrame: durante la transición el navegador no pinta
            // cuadros, así que esperar uno la dejaría colgada hasta su límite
            function terminar() {
                observador.disconnect();
                clearTimeout(limite);
                setTimeout(resolver, 40);
            }

            observador.observe(contenido, { childList: true, subtree: true });
        });
    }

    function esEnlaceInterno(evento, enlace) {
        if (!enlace || evento.defaultPrevented || evento.button !== 0) {
            return false;
        }

        if (evento.metaKey || evento.ctrlKey || evento.shiftKey || evento.altKey) {
            return false;
        }

        if (enlace.target && enlace.target !== "_self") {
            return false;
        }

        if (enlace.hasAttribute("download") || enlace.origin !== location.origin) {
            return false;
        }

        // Los endpoints de autenticación son peticiones reales al servidor
        if (enlace.pathname.startsWith("/auth/")) {
            return false;
        }

        return enlace.pathname !== location.pathname;
    }

    // Posición en el menú; lo que no está en él (manual, registro...) va al final
    function posicionEnMenu(ruta) {
        const rutas = [...document.querySelectorAll(".main-nav a")].map((enlace) => enlace.pathname);
        const posicion = rutas.indexOf(ruta === "/" ? "/inicio" : ruta);

        return posicion < 0 ? rutas.length : posicion;
    }

    // El filo de la hoja es una curva suave: se recorre de arriba abajo
    function recorte(filo, avanza) {
        const puntos = [];

        for (let i = 0; i <= 12; i++) {
            const t = i / 12;
            const curva = CURVA_FILO * 4 * t * (1 - t) * (avanza ? 1 : -1);
            puntos.push(`${filo + curva}px ${t * 100}%`);
        }

        const lado = avanza ? "-400px" : "calc(100% + 400px)";
        return `polygon(${lado} 0%, ${puntos.join(", ")}, ${lado} 100%)`;
    }

    // Tira de papel doblado, con el pliegue en x = 160 y su sombra a ambos lados
    function crearDoblez() {
        const doblez = document.createElement("div");
        const c = CURVA_FILO * 2;

        doblez.className = "booker-doblez";
        doblez.setAttribute("aria-hidden", "true");
        doblez.innerHTML = `
            <svg viewBox="0 0 320 100" preserveAspectRatio="none">
                <defs>
                    <linearGradient id="doblez-sombra">
                        <stop offset="0" stop-color="#050706" stop-opacity="0" />
                        <stop offset="0.45" stop-color="#050706" stop-opacity="0.55" />
                        <stop offset="0.6" stop-color="#050706" stop-opacity="0.6" />
                        <stop offset="1" stop-color="#050706" stop-opacity="0" />
                    </linearGradient>
                    <linearGradient id="doblez-papel">
                        <stop offset="0" stop-color="#E0B166" />
                        <stop offset="0.05" stop-color="#5E563F" />
                        <stop offset="0.6" stop-color="#9A9174" />
                        <stop offset="1" stop-color="#2E2A20" />
                    </linearGradient>
                </defs>
                <rect width="320" height="100" fill="url(#doblez-sombra)" />
                <path d="M64 0 Q${64 + c * 1.8} 50 64 100 L160 100 Q${160 + c} 50 160 0 Z"
                      fill="url(#doblez-papel)" />
            </svg>`;

        return doblez;
    }

    async function pasarPagina(enlace) {
        const avanza = posicionEnMenu(enlace.pathname) >= posicionEnMenu(location.pathname);
        const doblez = sinMovimiento() ? null : crearDoblez();
        const pasada = {};

        pasadaActual = pasada;
        raiz.classList.toggle("booker-pasando", doblez !== null);

        const transicion = document.startViewTransition(async () => {
            navegadoEn = performance.now();
            window.Blazor.navigateTo(enlace.href);
            await esperarPaginaNueva();

            // Si otro clic ya abrió otra transición, esta hoja sobra
            if (doblez && pasadaActual === pasada) {
                document.body.appendChild(doblez);
            }
        });

        try {
            await transicion.ready;

            if (doblez) {
                moverHoja(avanza);
            }
        } catch {
            // Un clic nuevo interrumpió esta hoja: la navegación sigue igual
        }

        await transicion.finished.catch(() => {});
        doblez?.remove();

        if (pasadaActual === pasada) {
            raiz.classList.remove("booker-pasando");
        }
    }

    function moverHoja(avanza) {
        const ancho = innerWidth;
        const desde = avanza ? ancho + 160 : -160;
        const hasta = avanza ? -160 : ancho + 160;
        const tiempo = { duration: DURACION_HOJA, easing: EASE_HOJA, fill: "both" };
        const espejo = avanza ? 1 : -1;

        raiz.animate(
            { clipPath: [recorte(desde, avanza), recorte(hasta, avanza)] },
            { ...tiempo, pseudoElement: "::view-transition-old(root)" }
        );

        raiz.animate(
            {
                transform: [desde, hasta].map((x) => `translateX(${x - 160}px) scaleX(${espejo})`)
            },
            { ...tiempo, pseudoElement: "::view-transition-new(doblez)" }
        );
    }

    document.addEventListener("click", (evento) => {
        const enlace = evento.target.closest?.("a[href]");

        if (!esEnlaceInterno(evento, enlace)) {
            return;
        }

        if (!document.startViewTransition || !window.Blazor?.navigateTo) {
            return;
        }

        evento.preventDefault();
        pasarPagina(enlace);
    }, true);

    /* ----------------------------------------------------------------------
       2. FLIP en listas
       Un contenedor con [data-flip-grupo] y elementos con [data-flip="clave"].
       Antes de cada interacción se guarda dónde está cada elemento; cuando
       Blazor vuelve a pintar, cada uno viaja desde su sitio anterior, los
       nuevos entran repartidos como cartas y los que salen se pliegan.
       ---------------------------------------------------------------------- */

    const instantaneas = new WeakMap();
    const clavesConocidas = new WeakMap();

    function medir(elemento) {
        const caja = elemento.getBoundingClientRect();

        return {
            x: caja.left + scrollX,
            y: caja.top + scrollY,
            ancho: caja.width,
            alto: caja.height
        };
    }

    function tomarInstantanea() {
        const momento = performance.now();

        document.querySelectorAll("[data-flip-grupo]").forEach((grupo) => {
            const mapa = new Map();

            grupo.querySelectorAll("[data-flip]").forEach((elemento) => {
                mapa.set(elemento.dataset.flip, {
                    ...medir(elemento),
                    html: elemento.outerHTML
                });
            });

            instantaneas.set(grupo, { momento, mapa });
        });
    }

    ["pointerdown", "keydown", "submit", "change"].forEach((tipo) => {
        addEventListener(tipo, tomarInstantanea, true);
    });

    function repartir(elementos, retrasoInicial) {
        elementos.forEach((elemento, indice) => {
            elemento.animate(
                [
                    { opacity: 0, transform: "translateY(28px) rotate(-3deg) scale(0.94)" },
                    { opacity: 1, transform: "none" }
                ],
                {
                    duration: 620,
                    delay: retrasoInicial + Math.min(indice, 14) * 45,
                    easing: EASE_OUT,
                    fill: "backwards"
                }
            );
        });
    }

    function plegarFantasma(antes) {
        const plantilla = document.createElement("template");
        plantilla.innerHTML = antes.html.trim();

        const fantasma = plantilla.content.firstElementChild;

        if (!fantasma) {
            return;
        }

        fantasma.querySelectorAll("[id]").forEach((nodo) => nodo.removeAttribute("id"));
        fantasma.removeAttribute("id");
        fantasma.removeAttribute("data-flip");
        fantasma.inert = true;
        fantasma.classList.add("booker-fantasma");
        Object.assign(fantasma.style, {
            left: `${antes.x}px`,
            top: `${antes.y}px`,
            width: `${antes.ancho}px`,
            height: `${antes.alto}px`
        });

        document.body.appendChild(fantasma);

        fantasma.animate(
            [
                { opacity: 1, transform: "perspective(900px) rotateX(0deg)" },
                { opacity: 0, transform: "perspective(900px) rotateX(-80deg) translateY(24px)" }
            ],
            { duration: 520, easing: EASE_IN_OUT, fill: "forwards" }
        ).finished.then(() => fantasma.remove());
    }

    function animarGrupo(grupo) {
        const elementos = [...grupo.querySelectorAll("[data-flip]")];
        const conocidas = clavesConocidas.get(grupo) ?? new Set();
        const primeraVez = !clavesConocidas.has(grupo);
        clavesConocidas.set(grupo, conocidas);

        const guardado = instantaneas.get(grupo);

        // Sin instantánea: lo que aparece por primera vez (al llegar a la página
        // o cuando terminan de cargar los datos) entra repartido como cartas
        if (!guardado || performance.now() - guardado.momento > 6000) {
            const recienLlegados = elementos.filter((elemento) => !conocidas.has(elemento.dataset.flip));
            elementos.forEach((elemento) => conocidas.add(elemento.dataset.flip));

            // Al pasar de página las tarjetas ya están en su sitio: solo se mueve la hoja
            if (performance.now() - navegadoEn > 2500) {
                repartir(recienLlegados, primeraVez ? 240 : 60);
            }

            return;
        }

        instantaneas.delete(grupo);

        const presentes = new Set();
        const nuevos = [];

        elementos.forEach((elemento) => {
            const clave = elemento.dataset.flip;
            const antes = guardado.mapa.get(clave);
            presentes.add(clave);
            conocidas.add(clave);

            if (!antes) {
                nuevos.push(elemento);
                return;
            }

            const ahora = medir(elemento);
            const dx = antes.x - ahora.x;
            const dy = antes.y - ahora.y;

            if (Math.abs(dx) < 1 && Math.abs(dy) < 1) {
                return;
            }

            elemento.animate(
                [
                    { transform: `translate(${dx}px, ${dy}px)` },
                    { transform: "none" }
                ],
                { duration: 560, easing: EASE_IN_OUT }
            );
        });

        guardado.mapa.forEach((antes, clave) => {
            if (!presentes.has(clave)) {
                plegarFantasma(antes);
            }
        });

        repartir(nuevos, 120);
    }

    let pintadoPendiente = false;

    const observadorListas = new MutationObserver(() => {
        if (pintadoPendiente || sinMovimiento()) {
            return;
        }

        pintadoPendiente = true;

        requestAnimationFrame(() => {
            pintadoPendiente = false;
            document.querySelectorAll("[data-flip-grupo]").forEach(animarGrupo);
            prepararPortada();
            prepararLogin();
        });
    });

    function iniciarObservador() {
        observadorListas.observe(document.body, {
            childList: true,
            subtree: true,
            attributes: true,
            attributeFilter: ["data-flip"]
        });

        document.querySelectorAll("[data-flip-grupo]").forEach((grupo) => {
            if (!sinMovimiento()) {
                animarGrupo(grupo);
            }
        });

        prepararPortada();
        prepararLogin();
    }

    /* ----------------------------------------------------------------------
       3. Libros del catálogo: se inclinan hacia el puntero y la luz de la
       vela recorre la portada.
       ---------------------------------------------------------------------- */

    let libroActivo = null;

    function soltarLibro(libro) {
        const portada = libro?.querySelector(".book-cover");

        if (!portada) {
            return;
        }

        libro.classList.remove("book-card--inclinado");
        portada.style.transform = "";
    }

    document.addEventListener("pointermove", (evento) => {
        if (!punteroFino.matches || sinMovimiento()) {
            return;
        }

        const libro = evento.target.closest?.(".book-card");

        if (libro !== libroActivo) {
            soltarLibro(libroActivo);
            libroActivo = libro;
        }

        if (!libro) {
            return;
        }

        const portada = libro.querySelector(".book-cover");
        const caja = portada.getBoundingClientRect();
        const x = (evento.clientX - caja.left) / caja.width;
        const y = (evento.clientY - caja.top) / caja.height;

        libro.classList.add("book-card--inclinado");
        portada.style.transform =
            `rotateY(${(x - 0.5) * 22}deg) rotateX(${(0.5 - y) * 14}deg) translateZ(18px)`;
        portada.style.setProperty("--luz-x", `${x * 100}%`);
        portada.style.setProperty("--luz-y", `${y * 100}%`);
    }, { passive: true });

    document.addEventListener("pointerleave", () => {
        soltarLibro(libroActivo);
        libroActivo = null;
    });

    /* ----------------------------------------------------------------------
       4. Portada: capas de bosque en profundidad, ascuas que flotan y un
       botón que guarda la luz donde está el puntero.
       ---------------------------------------------------------------------- */

    function prepararPortada() {
        const banner = document.querySelector(".home-banner:not([data-vivo])");

        if (!banner || sinMovimiento()) {
            return;
        }

        banner.dataset.vivo = "";

        const capas = [...banner.querySelectorAll("[data-profundidad]")];
        let destinoX = 0;
        let destinoY = 0;
        let actualX = 0;
        let actualY = 0;
        let girando = false;

        function moverCapas() {
            actualX += (destinoX - actualX) * 0.07;
            actualY += (destinoY - actualY) * 0.07;

            const desplazamiento = Math.min(scrollY, innerHeight);

            capas.forEach((capa) => {
                const profundidad = Number(capa.dataset.profundidad);
                capa.style.transform =
                    `translate3d(${actualX * profundidad * -40}px, ` +
                    `${actualY * profundidad * -18 + desplazamiento * profundidad * 0.35}px, 0) ` +
                    `scale(${1.06 + profundidad * 0.04})`;
            });

            if (Math.abs(destinoX - actualX) + Math.abs(destinoY - actualY) > 0.001) {
                requestAnimationFrame(moverCapas);
            } else {
                girando = false;
            }
        }

        function pedirCuadro() {
            if (!girando) {
                girando = true;
                requestAnimationFrame(moverCapas);
            }
        }

        banner.addEventListener("pointermove", (evento) => {
            const caja = banner.getBoundingClientRect();
            destinoX = (evento.clientX - caja.left) / caja.width - 0.5;
            destinoY = (evento.clientY - caja.top) / caja.height - 0.5;
            pedirCuadro();
        });

        addEventListener("scroll", pedirCuadro, { passive: true });
        pedirCuadro();

        // El botón guarda la luz de la vela bajo el puntero
        const boton = banner.querySelector(".home-banner__cta");

        boton?.addEventListener("pointermove", (evento) => {
            const caja = boton.getBoundingClientRect();
            boton.style.setProperty("--luz-x", `${evento.clientX - caja.left}px`);
            boton.style.setProperty("--luz-y", `${evento.clientY - caja.top}px`);
        });

        const lienzo = banner.querySelector(".home-banner__ascuas");

        if (lienzo) {
            encenderAscuas(banner, lienzo);
        }
    }

    function encenderAscuas(banner, lienzo, maximo = 90) {
        const contexto = lienzo.getContext("2d");
        const ascuas = [];
        let visible = true;
        let ancho = 0;
        let alto = 0;
        let punteroX = -9999;
        let punteroY = -9999;

        function ajustar() {
            const escala = Math.min(devicePixelRatio || 1, 2);
            ancho = banner.clientWidth;
            alto = banner.clientHeight;
            lienzo.width = ancho * escala;
            lienzo.height = alto * escala;
            contexto.setTransform(escala, 0, 0, escala, 0, 0);
        }

        function nuevaAscua(desdeAbajo) {
            return {
                x: Math.random() * ancho,
                y: desdeAbajo ? alto + Math.random() * 40 : Math.random() * alto,
                radio: 0.6 + Math.random() * 2.2,
                velocidad: 0.25 + Math.random() * 0.7,
                fase: Math.random() * Math.PI * 2,
                vida: 0.4 + Math.random() * 0.6,
                empujeX: 0
            };
        }

        ajustar();

        const cantidad = Math.round(Math.min(maximo, ancho / 16));

        for (let i = 0; i < cantidad; i++) {
            ascuas.push(nuevaAscua(false));
        }

        function dibujar(tiempo) {
            if (!visible || !banner.isConnected) {
                return;
            }

            contexto.clearRect(0, 0, ancho, alto);
            contexto.globalCompositeOperation = "lighter";

            ascuas.forEach((ascua, indice) => {
                const dx = ascua.x - punteroX;
                const dy = ascua.y - punteroY;
                const distancia = Math.hypot(dx, dy);

                // El puntero aparta las ascuas, como el aire al pasar la mano
                if (distancia < 120) {
                    ascua.empujeX += (dx / distancia) * 0.6;
                    ascua.y += (dy / distancia) * 0.6;
                }

                ascua.empujeX *= 0.94;
                ascua.y -= ascua.velocidad;
                ascua.x += Math.sin(tiempo / 1400 + ascua.fase) * 0.35 + ascua.empujeX;

                if (ascua.y < -20) {
                    ascuas[indice] = nuevaAscua(true);
                    return;
                }

                const parpadeo = 0.55 + Math.sin(tiempo / 260 + ascua.fase * 3) * 0.45;
                const brillo = contexto.createRadialGradient(ascua.x, ascua.y, 0, ascua.x, ascua.y, ascua.radio * 5);
                brillo.addColorStop(0, `rgba(245, 221, 166, ${0.9 * parpadeo * ascua.vida})`);
                brillo.addColorStop(0.35, `rgba(224, 177, 102, ${0.45 * parpadeo * ascua.vida})`);
                brillo.addColorStop(1, "rgba(224, 177, 102, 0)");
                contexto.fillStyle = brillo;
                contexto.beginPath();
                contexto.arc(ascua.x, ascua.y, ascua.radio * 5, 0, Math.PI * 2);
                contexto.fill();
            });

            requestAnimationFrame(dibujar);
        }

        banner.addEventListener("pointermove", (evento) => {
            const caja = banner.getBoundingClientRect();
            punteroX = evento.clientX - caja.left;
            punteroY = evento.clientY - caja.top;
        });

        banner.addEventListener("pointerleave", () => {
            punteroX = -9999;
            punteroY = -9999;
        });

        // Solo se dibuja mientras la portada está a la vista
        new IntersectionObserver(([entrada]) => {
            const estabaVisible = visible;
            visible = entrada.isIntersecting;

            if (visible && !estabaVisible) {
                requestAnimationFrame(dibujar);
            }
        }).observe(banner);

        addEventListener("resize", ajustar);
        requestAnimationFrame(dibujar);
    }

    // Unas pocas ascuas detrás del contenido, en todas las páginas
    function encenderAmbiente() {
        if (sinMovimiento()) {
            return;
        }

        const ambiente = document.createElement("div");
        ambiente.className = "booker-ambiente";
        ambiente.setAttribute("aria-hidden", "true");

        const lienzo = document.createElement("canvas");
        ambiente.appendChild(lienzo);
        document.body.appendChild(ambiente);
        encenderAscuas(ambiente, lienzo, 16);
    }

    /* ----------------------------------------------------------------------
       5. Login: al enviar, la hoja del formulario se pasa antes de viajar
       al servidor. La tapa que se abre y el temblor de error son CSS.
       ---------------------------------------------------------------------- */

    function prepararLogin() {
        const formulario = document.querySelector(".auth form:not([data-vivo])");

        if (!formulario) {
            return;
        }

        formulario.dataset.vivo = "";

        formulario.addEventListener("submit", (evento) => {
            if (sinMovimiento() || formulario.dataset.enviando) {
                return;
            }

            evento.preventDefault();
            formulario.dataset.enviando = "true";
            sessionStorage.setItem("booker-hoja-pasada", "1");
            formulario.closest(".auth").classList.add("auth--pasando");
            setTimeout(() => formulario.submit(), 520);
        });
    }

    // La hoja ya se pasó en el login: no repetir la transición entre documentos
    addEventListener("pageswap", (evento) => {
        if (sessionStorage.getItem("booker-hoja-pasada")) {
            sessionStorage.removeItem("booker-hoja-pasada");
            evento.viewTransition?.skipTransition();
        }
    });

    /* ----------------------------------------------------------------------
       6. Chispas: el puntero deja una estela corta de chispas de vela y
       cada clic suelta un puñado. Un solo lienzo fijo, que se duerme
       cuando no queda ninguna chispa.
       ---------------------------------------------------------------------- */

    function encenderChispas() {
        if (!punteroFino.matches || sinMovimiento()) {
            return;
        }

        const lienzo = document.createElement("canvas");
        lienzo.className = "booker-chispas";
        lienzo.setAttribute("aria-hidden", "true");
        document.body.appendChild(lienzo);

        const contexto = lienzo.getContext("2d");
        const chispas = [];
        let activo = false;
        let ultimoX = 0;
        let ultimoY = 0;

        function ajustar() {
            const escala = Math.min(devicePixelRatio || 1, 2);
            lienzo.width = innerWidth * escala;
            lienzo.height = innerHeight * escala;
            contexto.setTransform(escala, 0, 0, escala, 0, 0);
        }

        function soltar(x, y, cantidad, fuerza) {
            for (let i = 0; i < cantidad; i++) {
                const angulo = Math.random() * Math.PI * 2;
                const impulso = Math.random() * fuerza;

                chispas.push({
                    x,
                    y,
                    vx: Math.cos(angulo) * impulso,
                    vy: Math.sin(angulo) * impulso - fuerza * 0.4,
                    vida: 1,
                    desgaste: 0.018 + Math.random() * 0.03,
                    radio: 0.8 + Math.random() * 1.6
                });
            }

            if (!activo) {
                activo = true;
                requestAnimationFrame(dibujar);
            }
        }

        function dibujar() {
            contexto.clearRect(0, 0, innerWidth, innerHeight);
            contexto.globalCompositeOperation = "lighter";

            for (let i = chispas.length - 1; i >= 0; i--) {
                const chispa = chispas[i];
                chispa.vx *= 0.96;
                chispa.vy = chispa.vy * 0.96 - 0.04;
                chispa.x += chispa.vx;
                chispa.y += chispa.vy;
                chispa.vida -= chispa.desgaste;

                if (chispa.vida <= 0) {
                    chispas.splice(i, 1);
                    continue;
                }

                contexto.fillStyle = `rgba(245, 214, 150, ${chispa.vida})`;
                contexto.shadowColor = "rgba(224, 177, 102, 0.9)";
                contexto.shadowBlur = 8;
                contexto.beginPath();
                contexto.arc(chispa.x, chispa.y, chispa.radio * chispa.vida, 0, Math.PI * 2);
                contexto.fill();
            }

            if (chispas.length) {
                requestAnimationFrame(dibujar);
            } else {
                activo = false;
                contexto.clearRect(0, 0, innerWidth, innerHeight);
            }
        }

        addEventListener("pointermove", (evento) => {
            const recorrido = Math.hypot(evento.clientX - ultimoX, evento.clientY - ultimoY);
            ultimoX = evento.clientX;
            ultimoY = evento.clientY;

            // Solo deja chispas cuando el puntero se mueve con ganas
            if (recorrido > 6 && chispas.length < 160) {
                soltar(evento.clientX, evento.clientY, 1, 1.2);
            }
        }, { passive: true });

        addEventListener("pointerdown", (evento) => {
            soltar(evento.clientX, evento.clientY, 14, 3.2);
        }, { passive: true });

        addEventListener("resize", ajustar);
        ajustar();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", () => {
            iniciarObservador();
            encenderChispas();
            encenderAmbiente();
        });
    } else {
        iniciarObservador();
        encenderChispas();
        encenderAmbiente();
    }
})();
