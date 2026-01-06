// Main page functionality
document.addEventListener('DOMContentLoaded', () => {
    const productsGrid = document.getElementById('products-grid');
    const filterButtons = document.querySelectorAll('.filter-btn');
    const categoryCards = document.querySelectorAll('.category-card');
    
    let currentFilter = 'all';
    
    // Load and display products
    function displayProducts(filter = 'all') {
        if (!productsGrid) return;
        
        const filteredProducts = getProductsByCategory(filter);
        productsGrid.innerHTML = '';
        
        if (filteredProducts.length === 0) {
            productsGrid.innerHTML = '<p style="grid-column: 1/-1; text-align: center; padding: 2rem;">Bu kategoride ürün bulunamadı.</p>';
            return;
        }
        
        filteredProducts.forEach(product => {
            const productCard = createProductCard(product);
            productsGrid.appendChild(productCard);
        });
    }
    
    // Create product card element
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
    
    // Get category name in Turkish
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
    
    // Filter button click handlers
    if (filterButtons.length > 0) {
        filterButtons.forEach(btn => {
            btn.addEventListener('click', () => {
                // Update active state
                filterButtons.forEach(b => b.classList.remove('active'));
                btn.classList.add('active');
                
                // Update filter and display products
                currentFilter = btn.dataset.filter;
                displayProducts(currentFilter);
            });
        });
    }
    
    // Category card click handlers
    if (categoryCards.length > 0) {
        categoryCards.forEach(card => {
            card.addEventListener('click', () => {
                const category = card.dataset.category;
                currentFilter = category;
                
                // Update filter buttons
                filterButtons.forEach(b => {
                    b.classList.remove('active');
                    if (b.dataset.filter === category) {
                        b.classList.add('active');
                    }
                });
                
                displayProducts(category);
                
                // Scroll to products section
                const productsSection = document.querySelector('.products-section');
                if (productsSection) {
                    productsSection.scrollIntoView({ behavior: 'smooth' });
                }
            });
        });
    }
    
    // Initial display
    displayProducts('all');
});
