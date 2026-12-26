// Menu chuyên mục trên màn hình nhỏ.
(function () {
    var button = document.querySelector(".menu-toggle");
    var links = document.getElementById("category-links");
    if (!button || !links) return;

    document.documentElement.classList.add("has-menu");
    button.addEventListener("click", function () {
        var isOpen = links.classList.toggle("is-open");
        button.setAttribute("aria-expanded", String(isOpen));
    });
})();
