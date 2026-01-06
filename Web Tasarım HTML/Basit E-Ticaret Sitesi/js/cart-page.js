// Cart page functionality
document.addEventListener('DOMContentLoaded', () => {
    displayCartItems();
    updateCartSummary();
    
    // Make functions available globally
    window.removeFromCart = removeFromCartWrapper;
    window.updateCartQuantity = updateCartQuantityWrapper;
});

function displayCartItems() {
    const cartItemsContainer = document.getElementById('cart-items-container');
    const emptyCartMessage = document.getElementById('empty-cart-message');
    
    if (!cartItemsContainer || !emptyCartMessage) return;
    
    if (cart.length === 0) {
        cartItemsContainer.style.display = 'none';
        emptyCartMessage.style.display = 'block';
        return;
    }
    
    cartItemsContainer.style.display = 'block';
    emptyCartMessage.style.display = 'none';
    cartItemsContainer.innerHTML = '';
    
    cart.forEach(item => {
        const cartItem = createCartItemElement(item);
        cartItemsContainer.appendChild(cartItem);
    });
}

function createCartItemElement(item) {
    const cartItem = document.createElement('div');
    cartItem.className = 'cart-item';
    cartItem.innerHTML = `
        <img src="${item.image}" alt="${item.name}" class="cart-item-image" onerror="this.src='https://via.placeholder.com/120x120?text=Ürün+Görseli'">
        <div class="cart-item-info">
            <h3 class="cart-item-title">${item.name}</h3>
            <div class="cart-item-price">${formatPrice(item.price)}</div>
            <div class="cart-item-actions">
                <div class="quantity-selector">
                    <button class="qty-btn" onclick="updateCartQuantity(${item.id}, ${item.quantity - 1})">-</button>
                    <input type="number" value="${item.quantity}" min="1" max="10" 
                           onchange="updateCartQuantity(${item.id}, parseInt(this.value))">
                    <button class="qty-btn" onclick="updateCartQuantity(${item.id}, ${item.quantity + 1})">+</button>
                </div>
                <button class="btn-add-to-cart" style="background: var(--danger-color);" 
                        onclick="removeFromCart(${item.id})">Kaldır</button>
            </div>
        </div>
    `;
    
    return cartItem;
}

function updateCartSummary() {
    const subtotal = getCartTotal();
    const shipping = subtotal > 0 ? 25 : 0;
    const total = subtotal + shipping;
    
    const subtotalEl = document.getElementById('cart-subtotal');
    const shippingEl = document.getElementById('cart-shipping');
    const totalEl = document.getElementById('cart-total');
    
    if (subtotalEl) subtotalEl.textContent = formatPrice(subtotal);
    if (shippingEl) shippingEl.textContent = formatPrice(shipping);
    if (totalEl) totalEl.textContent = formatPrice(total);
    
    const checkoutBtn = document.getElementById('checkout-btn');
    if (checkoutBtn) {
        checkoutBtn.disabled = cart.length === 0;
        
        if (cart.length > 0) {
            checkoutBtn.addEventListener('click', () => {
                window.location.href = 'checkout.html';
            });
        }
    }
}

// Wrapper functions to refresh display
function removeFromCartWrapper(productId) {
    removeFromCart(productId);
    displayCartItems();
    updateCartSummary();
}

function updateCartQuantityWrapper(productId, quantity) {
    updateCartQuantity(productId, quantity);
    displayCartItems();
    updateCartSummary();
}
