document.addEventListener("DOMContentLoaded", () => {
    /* ================== MODAL DE ELIMINAR ================== */

    const modal = document.getElementById("modal");
    const deleteBtns = document.querySelectorAll(".delete-btn");

    deleteBtns.forEach(btn => {
        btn.addEventListener("click", () => {
            modal.style.display = "flex";
        });
    });

    function closeModal() {
        modal.style.display = "none";
    }

    window.addEventListener("click", (e) => {
        if (e.target === modal) closeModal();
    });



    /* ================== NOTIFICACIONES ================== */

    const notifIcon = document.getElementById("notifIcon");
    const notifContainer = document.getElementById("notifications");
    const notifBadge = document.getElementById("notifBadge");

    if (!notifIcon || !notifContainer || !notifBadge) {
        console.error("Elementos de notificación no encontrados");
        return;
    }

    let notifCount = 0;
    let pendingNotifs = [];

    function updateBadge() {
        notifBadge.style.display = notifCount > 0 ? "block" : "none";
        notifBadge.textContent = notifCount;
    }

    function addPendingNotification(title, subtitle, time) {
        pendingNotifs.push({ title, subtitle, time });
        notifCount++;
        updateBadge();
    }

    function showNotifications() {
        notifContainer.innerHTML = "";

        pendingNotifs.forEach(data => {
            const box = document.createElement("div");
            box.className = "notification";
            box.innerHTML = `
                <div class="close-btn">×</div>
                <div class="inner-bubble">
                    <div class="icon-div"></div>
                    <div class="text">
                        <div class="title">${data.title}</div>
                        <div class="subtitle">${data.subtitle}</div>
                    </div>
                    <div class="time">${data.time}</div>
                </div>
            `;

            notifContainer.appendChild(box);
            setTimeout(() => box.classList.add("show"), 50);
            box.querySelector(".close-btn").onclick = () => box.remove();
        });

        pendingNotifs = [];
        notifCount = 0;
        updateBadge();
    }

    notifIcon.addEventListener("click", showNotifications);

    /* ================== SIGNALR ================== */

    if (typeof signalR === "undefined") {
        console.error("SignalR no está cargado");
        return;
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/solicitudes")
        .withAutomaticReconnect()
        .build();

    connection.on("NuevaSolicitud", data => {
        addPendingNotification(
            "Nueva solicitud de registro",
            data.nombreRestaurante,
            new Date(data.fechaSolicitud).toLocaleTimeString([], {
                hour: "2-digit",
                minute: "2-digit"
            })
        );
    });

    connection.start()
        .then(() => console.log("SignalR conectado"))
        .catch(err => console.error("Error SignalR:", err));

    /* ================== MENÚ USUARIO ================== */

    const userIcon = document.getElementById("userIcon");
    const userMenu = document.getElementById("userMenu");

    if (userIcon && userMenu) {
        userIcon.addEventListener("click", e => {
            e.stopPropagation();
            userMenu.style.display =
                userMenu.style.display === "block" ? "none" : "block";
        });

        document.addEventListener("click", e => {
            if (!userMenu.contains(e.target) && e.target !== userIcon) {
                userMenu.style.display = "none";
            }
        });
    }

    function closeModal() {
        const modal = document.getElementById("modal");
        if (modal) {
            modal.style.display = "none";
        }
    }
});
