// Add hovered class to selected list item
document.querySelectorAll(".navigation li").forEach((item) => {
    item.addEventListener("mouseover", function () {
        document.querySelectorAll(".navigation li").forEach((li) => li.classList.remove("hovered"));
        this.classList.add("hovered");
    });
});

// Sidebar Toggle
document.addEventListener("DOMContentLoaded", function () {
    let toggle = document.querySelector(".toggle");
    let navigation = document.querySelector(".navigation");
    let body = document.querySelector("body");
    let main = document.querySelector(".main");

    toggle.addEventListener("click", function () {
        navigation.classList.toggle("active");
        body.classList.toggle("active");
        main.classList.toggle("active");

        // Adjust content margin dynamically
        let content = document.querySelector(".content");
        if (navigation.classList.contains("active")) {
            content.style.marginLeft = "60px"; // Adjust when sidebar is collapsed
        } else {
            content.style.marginLeft = "280px"; // Adjust when sidebar is expanded
        }
        let hbar = document.querySelector(".hbar");
        if (navigation.classList.contains("active")) {
            content.style.marginLeft = "60px"; // Adjust when sidebar is collapsed
        } else {
            content.style.marginLeft = "280px"; // Adjust when sidebar is expanded
        }
    });
});

// Function to toggle the dropdown
function toggleDropdown() {
    document.getElementById("dropdownMenu").classList.toggle("show");
}

// Close dropdown when clicking outside
window.onclick = function (event) {
    if (!event.target.matches('.dots-btn')) {
        document.querySelectorAll(".dropdown-content").forEach(dropdown => {
            dropdown.classList.remove("show");
        });
    }
};
