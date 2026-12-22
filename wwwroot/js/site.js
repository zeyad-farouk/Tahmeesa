document.addEventListener("DOMContentLoaded", () => {
    // 1. Mobile Navigation Toggle
    const navToggle = document.getElementById("navToggle");
    const navMenu = document.getElementById("navMenu");
    if (navToggle && navMenu) {
        navToggle.addEventListener("click", () => {
            navMenu.classList.toggle("open");
        });
    }

    // 2. Auto-hide TempData success alert
    const tempAlert = document.getElementById("tempSuccessAlert");
    if (tempAlert) {
        setTimeout(() => {
            tempAlert.style.opacity = "0";
            setTimeout(() => tempAlert.remove(), 400);
        }, 4000);
    }

    // 3. Dynamic Menu Filter & Live Search (No Page Refresh)
    const filterBtns = document.querySelectorAll(".filter-btn");
    const searchInput = document.getElementById("productSearch");
    const productCards = document.querySelectorAll("#productsGrid .product-card");
    const noProductsMsg = document.getElementById("noProductsMsg");
    const visibleCount = document.getElementById("visibleCount");

    let activeCategory = "all";

    function applyProductFilters() {
        if (!productCards.length) return;
        const term = (searchInput?.value || "").trim().toLowerCase();
        let shown = 0;

        productCards.forEach(card => {
            const cat = card.dataset.category || "";
            const text = (card.dataset.name || "").toLowerCase();
            const matchCat = activeCategory === "all" || cat === activeCategory;
            const matchText = !term || text.includes(term);

            if (matchCat && matchText && !card.dataset.deleted) {
                card.style.display = "flex";
                shown++;
            } else {
                card.style.display = "none";
            }
        });

        if (visibleCount) visibleCount.textContent = shown;
        if (noProductsMsg) noProductsMsg.style.display = shown === 0 ? "block" : "none";
    }

    filterBtns.forEach(btn => {
        btn.addEventListener("click", () => {
            filterBtns.forEach(b => b.classList.remove("active"));
            btn.classList.add("active");
            activeCategory = btn.dataset.filter || "all";
            applyProductFilters();
        });
    });

    if (searchInput) {
        searchInput.addEventListener("input", applyProductFilters);
    }

    // 4. Live Order Total Calculator
    const qtyInput = document.getElementById("orderQuantity");
    const liveTotal = document.getElementById("liveTotal");
    if (qtyInput && liveTotal) {
        const unitPrice = parseFloat(qtyInput.dataset.unitPrice || "0");
        const updateTotal = () => {
            const qty = parseInt(qtyInput.value || "0", 10);
            const total = qty > 0 ? qty * unitPrice : 0;
            liveTotal.textContent = total.toFixed(2) + " ج.م";
        };
        qtyInput.addEventListener("input", updateTotal);
        qtyInput.addEventListener("change", updateTotal);
        updateTotal();
    }

    // 5. Client-Side Form Validation
    const forms = document.querySelectorAll("form.needs-custom-validation");
    forms.forEach(form => {
        form.addEventListener("submit", (e) => {
            let isValid = true;
            form.querySelectorAll(".js-field-error").forEach(el => el.remove());
            form.querySelectorAll(".is-invalid").forEach(el => el.classList.remove("is-invalid"));

            const inputs = form.querySelectorAll("input, select, textarea");
            inputs.forEach(input => {
                if (input.type === "hidden" || input.type === "checkbox" || input.disabled) return;
                const val = input.value.trim();
                let errorMsg = "";

                if (input.hasAttribute("required") && !val) {
                    errorMsg = input.dataset.errorMsg || "الحقل ده مطلوب ومينفعش يفضل فاضي";
                } else if (input.type === "email" && val) {
                    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
                    if (!emailRegex.test(val)) {
                        errorMsg = "من فضلك اكتب بريد إلكتروني صحيح";
                    }
                } else if (input.hasAttribute("minlength") && val) {
                    const minLen = parseInt(input.getAttribute("minlength"), 10);
                    if (val.length < minLen) {
                        errorMsg = `لازم يكون ${minLen} حروف أو أرقام على الأقل`;
                    }
                } else if (input.dataset.match && val) {
                    const target = document.querySelector(input.dataset.match);
                    if (target && val !== target.value) {
                        errorMsg = "كلمتا المرور غير متطابقتين";
                    }
                }

                if (!errorMsg && input.type === "number" && val !== "") {
                    const num = parseFloat(val);
                    const min = input.hasAttribute("min") ? parseFloat(input.getAttribute("min")) : null;
                    const max = input.hasAttribute("max") ? parseFloat(input.getAttribute("max")) : null;
                    if (isNaN(num)) {
                        errorMsg = "ادخل رقم صحيح";
                    } else if (min !== null && num < min) {
                        errorMsg = `أقل قيمة مسموحة هي ${min}`;
                    } else if (max !== null && num > max) {
                        errorMsg = `أقصى قيمة متاحة هي ${max}`;
                    }
                }

                if (errorMsg) {
                    isValid = false;
                    input.classList.add("is-invalid");
                    const span = document.createElement("span");
                    span.className = "js-field-error";
                    span.textContent = errorMsg;
                    input.insertAdjacentElement("afterend", span);
                }
            });

            if (!isValid) {
                e.preventDefault();
            }
        });
    });
});

// Helper: Toast Notification
function showToast(message, isError = false) {
    const container = document.getElementById("toastContainer");
    if (!container) return;

    const toast = document.createElement("div");
    toast.className = "toast" + (isError ? " toast-error" : "");
    toast.textContent = message;
    container.appendChild(toast);

    setTimeout(() => {
        toast.style.opacity = "0";
        setTimeout(() => toast.remove(), 300);
    }, 3500);
}

// Helper: Read AntiForgeryToken
function getAntiForgeryToken() {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    return tokenInput ? tokenInput.value : "";
}

// AJAX Delete Product (Admin Only - No Page Refresh)
async function deleteProductAjax(btn) {
    const id = btn.dataset.id;
    const name = btn.dataset.name || "المنتج";
    if (!confirm(`متأكد إنك عايز تحذف "${name}" نهائياً من المنيو؟`)) return;

    btn.disabled = true;
    try {
        const body = new URLSearchParams({
            id: id,
            __RequestVerificationToken: getAntiForgeryToken()
        });

        const response = await fetch("/Products/DeleteAjax", {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" },
            body: body.toString()
        });

        const data = await response.json();
        if (data.success) {
            const card = btn.closest(".product-card");
            if (card) {
                card.dataset.deleted = "true";
                card.classList.add("removing");
                setTimeout(() => {
                    card.remove();
                    const remaining = document.querySelectorAll("#productsGrid .product-card").length;
                    const visibleCount = document.getElementById("visibleCount");
                    const noMsg = document.getElementById("noProductsMsg");
                    if (visibleCount) visibleCount.textContent = remaining;
                    if (noMsg && remaining === 0) noMsg.style.display = "block";
                }, 300);
            }
            showToast(data.message);
        } else {
            btn.disabled = false;
            showToast(data.message || "حصل خطأ أثناء الحذف", true);
        }
    } catch {
        btn.disabled = false;
        showToast("تعذر الاتصال بالسيرفر، جرب تاني", true);
    }
}

// AJAX Return / Cancel Order (User owns or Admin - No Page Refresh)
async function returnOrderAjax(btn) {
    const id = btn.dataset.id;
    const name = btn.dataset.name || "الطلب";
    if (!confirm(`متأكد إنك عايز تسترجع وتلغي طلب "${name}"؟`)) return;

    btn.disabled = true;
    try {
        const body = new URLSearchParams({
            id: id,
            __RequestVerificationToken: getAntiForgeryToken()
        });

        const response = await fetch("/Orders/ReturnOrder", {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" },
            body: body.toString()
        });

        const data = await response.json();
        if (data.success) {
            const row = btn.closest("tr");
            if (row) {
                row.classList.add("removing");
                setTimeout(() => {
                    row.remove();
                    updateOrdersSummary();
                }, 300);
            }
            showToast(data.message);
        } else {
            btn.disabled = false;
            showToast(data.message || "تعذر إلغاء الطلب", true);
        }
    } catch {
        btn.disabled = false;
        showToast("تعذر الاتصال بالسيرفر، جرب تاني", true);
    }
}

function updateOrdersSummary() {
    const rows = document.querySelectorAll("#ordersTableBody tr");
    const countBadge = document.getElementById("ordersCountBadge");
    const sumDisplay = document.getElementById("ordersTotalSum");
    const tableWrapper = document.getElementById("ordersTableWrapper");
    const emptyBox = document.getElementById("emptyOrdersBox");

    if (countBadge) countBadge.textContent = rows.length;

    let total = 0;
    rows.forEach(r => {
        total += parseFloat(r.dataset.orderTotal || "0");
    });
    if (sumDisplay) sumDisplay.textContent = total.toFixed(2) + " ج.م";

    if (rows.length === 0) {
        if (tableWrapper) tableWrapper.style.display = "none";
        if (emptyBox) emptyBox.style.display = "block";
    }
}