const title = document.getElementById("welcome-title");
const btn = document.getElementById("change-btn");

if (btn && title) {
    btn.addEventListener("click", () => {
        title.innerText = "MR: Ahmed Gamal Gaber";
        title.style.color = "orangered";
    });
}