// Checkout page functionality
document.addEventListener('DOMContentLoaded', () => {
    // Redirect if cart is empty
    if (cart.length === 0) {
        window.location.href = 'cart.html';
        return;
    }
    
    displayCheckoutItems();
    updateCheckoutSummary();
    
    // Shipping option change handler
    const shippingOptions = document.querySelectorAll('input[name="shipping"]');
    shippingOptions.forEach(option => {
        option.addEventListener('change', () => {
            updateCheckoutSummary();
        });
    });
    
    // Form submission
    const checkoutForm = document.getElementById('checkout-form');
    if (checkoutForm) {
        checkoutForm.addEventListener('submit', handleCheckout);
    }
});

function displayCheckoutItems() {
    const checkoutItemsList = document.getElementById('checkout-items-list');
    if (!checkoutItemsList) return;
    
    checkoutItemsList.innerHTML = '';
    
    cart.forEach(item => {
        const checkoutItem = document.createElement('div');
        checkoutItem.className = 'checkout-item';
        checkoutItem.innerHTML = `
            <img src="${item.image}" alt="${item.name}" class="checkout-item-image" onerror="this.src='https://via.placeholder.com/60x60?text=Ürün+Görseli'">
            <div class="checkout-item-info">
                <div class="checkout-item-title">${item.name}</div>
                <div class="checkout-item-details">Adet: ${item.quantity} × ${formatPrice(item.price)}</div>
            </div>
        `;
        checkoutItemsList.appendChild(checkoutItem);
    });
}

function updateCheckoutSummary() {
    const subtotal = getCartTotal();
    const selectedShipping = document.querySelector('input[name="shipping"]:checked');
    const shipping = selectedShipping && selectedShipping.value === 'express' ? 50 : 25;
    const total = subtotal + shipping;
    
    const subtotalEl = document.getElementById('checkout-subtotal');
    const shippingEl = document.getElementById('checkout-shipping');
    const totalEl = document.getElementById('checkout-total');
    
    if (subtotalEl) subtotalEl.textContent = formatPrice(subtotal);
    if (shippingEl) shippingEl.textContent = formatPrice(shipping);
    if (totalEl) totalEl.textContent = formatPrice(total);
}

function handleCheckout(e) {
    e.preventDefault();
    
    // Get form data
    const formData = {
        fullName: document.getElementById('full-name').value,
        email: document.getElementById('email').value,
        phone: document.getElementById('phone').value,
        address: document.getElementById('address').value,
        city: document.getElementById('city').value,
        district: document.getElementById('district').value,
        postalCode: document.getElementById('postal-code').value,
        shipping: document.querySelector('input[name="shipping"]:checked').value,
        items: cart,
        total: getCartTotal() + (document.querySelector('input[name="shipping"]:checked').value === 'express' ? 50 : 25)
    };
    
    // Generate order number
    const orderNumber = 'ORD-' + Date.now();
    
    // Save order to localStorage (in a real app, this would be sent to a server)
    const orders = JSON.parse(localStorage.getItem('orders')) || [];
    orders.push({
        orderNumber: orderNumber,
        date: new Date().toISOString(),
        ...formData
    });
    localStorage.setItem('orders', JSON.stringify(orders));
    
    // Clear cart
    clearCart();
    
    // Show success modal
    showSuccessModal(orderNumber);
}

function showSuccessModal(orderNumber) {
    const modal = document.getElementById('success-modal');
    const orderNumberEl = document.getElementById('order-number');
    
    if (!modal) return;
    
    if (orderNumberEl) orderNumberEl.textContent = orderNumber;
    modal.classList.add('show');
    
    // Close modal when clicking outside
    modal.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.classList.remove('show');
            window.location.href = 'index.html';
        }
    });
}
