const sidebarToggle = document.getElementById("sidebarToggle");
const sidebar = document.getElementById("sidebar");
const sidebarOverlay = document.getElementById("sidebarOverlay");

if (sidebarToggle && sidebar && sidebarOverlay) {

    sidebarToggle.addEventListener("click", function () {
        sidebar.classList.toggle("sidebar-open");
        sidebarOverlay.classList.toggle("active");
    });

    sidebarOverlay.addEventListener("click", function () {
        sidebar.classList.remove("sidebar-open");
        sidebarOverlay.classList.remove("active");
    });
}