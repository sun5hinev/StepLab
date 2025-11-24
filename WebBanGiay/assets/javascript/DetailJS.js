const productId = @Model.IdSP;
let selectedSize = null;
let quantity = 1;

function selectSize(btn, idSize) {
    document.querySelectorAll(".size-btn").forEach(b => b.classList.remove("btn-dark", "active"));
    btn.classList.add("btn-dark", "active");
    selectedSize = idSize;
}

function changeQuantity(delta) {
    quantity = Math.max(1, quantity + delta);
    document.getElementById("quantity").value = quantity;
}

function addToCart() {
    if (!selectedSize) {
        alert("Vui lòng chọn size!");
        return;
    }
    window.location.href = `/Shopping/AddToCart?idSP=${productId}&idSize=${selectedSize}&sl=${quantity}`;
}
