// Product detail page functionality
document.addEventListener('DOMContentLoaded', () => {
    const urlParams = new URLSearchParams(window.location.search);
    const productId = urlParams.get('id');
    
    if (!productId) {
        window.location.href = 'index.html';
        return;
    }
    
    const product = getProductById(productId);
    
    if (!product) {
        window.location.href = 'index.html';
        return;
    }
    
    // Display product details
    displayProductDetail(product);
    
    // Display related products
    displayRelatedProducts(product);
    
    // Quantity controls
    const decreaseBtn = document.getElementById('decrease-qty');
    const increaseBtn = document.getElementById('increase-qty');
    const quantityInput = document.getElementById('product-quantity');
    
    if (decreaseBtn) {
        decreaseBtn.addEventListener('click', () => {
            let qty = parseInt(quantityInput.value);
            if (qty > 1) {
                quantityInput.value = qty - 1;
            }
        });
    }
    
    if (increaseBtn) {
        increaseBtn.addEventListener('click', () => {
            let qty = parseInt(quantityInput.value);
            if (qty < 10) {
                quantityInput.value = qty + 1;
            }
        });
    }
    
    // Add to cart button
    const addToCartBtn = document.getElementById('add-to-cart-btn');
    if (addToCartBtn) {
        addToCartBtn.addEventListener('click', (e) => {
            e.stopPropagation();
            const quantity = parseInt(quantityInput.value) || 1;
            if (window.addToCart) {
                window.addToCart(product.id, quantity);
            }
        });
    }
});

function displayProductDetail(product) {
    // Update breadcrumb
    const categoryBreadcrumb = document.getElementById('product-category-breadcrumb');
    const nameBreadcrumb = document.getElementById('product-name-breadcrumb');
    if (categoryBreadcrumb) categoryBreadcrumb.textContent = getCategoryName(product.category);
    if (nameBreadcrumb) nameBreadcrumb.textContent = product.name;
    
    // Update product image
    const productImage = document.getElementById('product-detail-image');
    if (productImage) {
        productImage.src = product.image;
        productImage.alt = product.name;
        productImage.onerror = function() {
            this.src = 'https://via.placeholder.com/500x500?text=Ürün+Görseli';
        };
    }
    
    // Update product title
    const title = document.getElementById('product-detail-title');
    if (title) title.textContent = product.name;
    
    // Update product price
    const currentPrice = document.getElementById('product-detail-price');
    if (currentPrice) currentPrice.textContent = formatPrice(product.price);
    
    const oldPrice = document.getElementById('product-detail-old-price');
    if (oldPrice) {
        if (product.oldPrice) {
            oldPrice.textContent = formatPrice(product.oldPrice);
            oldPrice.style.display = 'inline';
        } else {
            oldPrice.style.display = 'none';
        }
    }
    
    // Update product description
    const description = document.getElementById('product-detail-description');
    if (description) description.textContent = product.description;
    
    // Update product specs
    const specsList = document.getElementById('product-detail-specs');
    if (specsList) {
        specsList.innerHTML = '';
        product.specs.forEach(spec => {
            const li = document.createElement('li');
            li.textContent = spec;
            specsList.appendChild(li);
        });
    }
}

function displayRelatedProducts(currentProduct) {
    const relatedProductsGrid = document.getElementById('related-products-grid');
    if (!relatedProductsGrid) return;
    
    const relatedProducts = products
        .filter(p => p.category === currentProduct.category && p.id !== currentProduct.id)
        .slice(0, 4);
    
    relatedProductsGrid.innerHTML = '';
    
    if (relatedProducts.length === 0) {
        relatedProductsGrid.innerHTML = '<p style="grid-column: 1/-1; text-align: center; padding: 2rem;">Benzer ürün bulunamadı.</p>';
        return;
    }
    
    relatedProducts.forEach(product => {
        const productCard = createProductCard(product);
        relatedProductsGrid.appendChild(productCard);
    });
}

function createProductCard(product) {
    const card = document.createElement('div');
    card.className = 'product-card';
    card.innerHTML = `
        <img src="${product.image}" alt="${product.name}" class="product-image" onerror="this.src='https://via.placeholder.com/400x300?text=Ürün+Görseli'">
        <div class="product-info">
            <div class="product-category">${getCategoryName(product.category)}</div>
            <h3 class="product-title">${product.name}</h3>
            <div class="product-price">
                <span class="current-price">${formatPrice(product.price)}</span>
                ${product.oldPrice ? `<span class="old-price">${formatPrice(product.oldPrice)}</span>` : ''}
            </div>
            <button class="btn-add-to-cart" data-product-id="${product.id}">Sepete Ekle</button>
        </div>
    `;
    
    // Add click event to navigate to product detail
    card.addEventListener('click', (e) => {
        if (e.target.classList.contains('btn-add-to-cart')) {
            e.stopPropagation();
            const productId = parseInt(e.target.getAttribute('data-product-id'));
            if (window.addToCart && productId) {
                window.addToCart(productId, 1);
            }
        } else {
            window.location.href = `product-detail.html?id=${product.id}`;
        }
    });
    
    return card;
}

function getCategoryName(category) {
    const categoryNames = {
        'elektronik': 'Elektronik',
        'giyim': 'Giyim',
        'ev-yasam': 'Ev & Yaşam',
        'spor': 'Spor',
        'kitap': 'Kitap',
        'kozmetik': 'Kozmetik'
    };
    return categoryNames[category] || category;
}

