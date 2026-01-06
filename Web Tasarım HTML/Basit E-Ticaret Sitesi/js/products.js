// Product Data
const products = [
    {
        id: 1,
        name: "iPhone 15 Pro",
        category: "elektronik",
        price: 45999,
        oldPrice: 49999,
        image: "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=400",
        description: "En yeni iPhone modeli ile teknolojinin zirvesine çıkın. A17 Pro çip, profesyonel kamera sistemi ve titanium tasarım.",
        specs: ["6.1 inç Super Retina XDR ekran", "A17 Pro çip", "48MP Ana kamera", "128GB depolama", "Titanium gövde"]
    },
    {
        id: 2,
        name: "Samsung Galaxy S24",
        category: "elektronik",
        price: 34999,
        oldPrice: 37999,
        image: "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=400",
        description: "Samsung'un en yeni amiral gemisi telefonu. Yapay zeka destekli kamera ve güçlü performans.",
        specs: ["6.2 inç Dynamic AMOLED ekran", "Snapdragon 8 Gen 3", "50MP Ana kamera", "256GB depolama", "IP68 su geçirmezlik"]
    },
    {
        id: 3,
        name: "MacBook Pro 14",
        category: "elektronik",
        price: 59999,
        oldPrice: 64999,
        image: "https://images.unsplash.com/photo-1541807084-5c52b6b3adef?w=400",
        description: "M3 çip ile güçlendirilmiş profesyonel dizüstü bilgisayar. Yaratıcılığınızı sınırları zorlayın.",
        specs: ["14.2 inç Liquid Retina XDR ekran", "M3 çip", "18 saat pil ömrü", "512GB SSD", "16GB RAM"]
    },
    {
        id: 4,
        name: "Nike Air Max 270",
        category: "spor",
        price: 3499,
        oldPrice: 3999,
        image: "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400",
        description: "Rahatlık ve stil bir arada. Günlük kullanım için ideal spor ayakkabısı.",
        specs: ["Hava yastıklı taban", "Nefes alabilir üst", "Çoklu renk seçenekleri", "Ayak bileği desteği"]
    },
    {
        id: 5,
        name: "Adidas Ultraboost 23",
        category: "spor",
        price: 3999,
        oldPrice: 4499,
        image: "https://images.unsplash.com/photo-1606107557195-0e29a4b5b4aa?w=400",
        description: "Koşu için optimize edilmiş üst düzey performans ayakkabısı.",
        specs: ["Boost teknolojisi", "Primeknit üst", "Torsion sistemi", "Hafif ve esnek"]
    },
    {
        id: 6,
        name: "Klasik Gömlek",
        category: "giyim",
        price: 299,
        oldPrice: 399,
        image: "https://images.unsplash.com/photo-1594938291221-94f313b0e69d?w=400",
        description: "Klasik kesim, kaliteli kumaş. İş ve günlük kullanım için ideal.",
        specs: ["%100 Pamuk", "Kolay ütülenir", "Çoklu beden", "Çoklu renk"]
    },
    {
        id: 7,
        name: "Kot Pantolon",
        category: "giyim",
        price: 599,
        oldPrice: 799,
        image: "https://images.unsplash.com/photo-1542272604-787c3835535d?w=400",
        description: "Rahat kesim, dayanıklı kumaş. Her mevsim için ideal.",
        specs: ["%98 Pamuk, %2 Elastan", "Slim fit", "Çoklu beden", "Klasik mavi"]
    },
    {
        id: 8,
        name: "Klasik Ceket",
        category: "giyim",
        price: 1299,
        oldPrice: 1599,
        image: "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=400",
        description: "Şık ve zarif tasarım. Resmi ve yarı resmi etkinlikler için.",
        specs: ["%100 Yün", "Astarlı", "Çoklu beden", "Klasik siyah"]
    },
    {
        id: 9,
        name: "Kahve Makinesi",
        category: "ev-yasam",
        price: 2499,
        oldPrice: 2999,
        image: "https://images.unsplash.com/photo-1517487881594-2787fef5ebf7?w=400",
        description: "Evde barista kalitesinde kahve yapın. Otomatik espresso makinesi.",
        specs: ["15 bar basınç", "1.5L su tankı", "Buhar çubuğu", "Otomatik köpük"]
    },
    {
        id: 10,
        name: "Yatak Takımı",
        category: "ev-yasam",
        price: 899,
        oldPrice: 1199,
        image: "https://images.unsplash.com/photo-1586105251261-72a756497a11?w=400",
        description: "Yumuşak ve nefes alabilir pamuklu yatak takımı. Rahat uyku garantisi.",
        specs: ["%100 Pamuk", "Çift kişilik", "Yıkanabilir", "Çoklu renk"]
    },
    {
        id: 11,
        name: "Masa Lambası",
        category: "ev-yasam",
        price: 199,
        oldPrice: 299,
        image: "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=400",
        description: "Modern tasarım, ayarlanabilir parlaklık. Çalışma masası için ideal.",
        specs: ["LED teknolojisi", "Dokunmatik kontrol", "Ayarlanabilir açı", "USB şarj"]
    },
    {
        id: 12,
        name: "Harry Potter Seti",
        category: "kitap",
        price: 599,
        oldPrice: 799,
        image: "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=400",
        description: "J.K. Rowling'in efsanevi serisi. 7 kitap bir arada.",
        specs: ["7 kitap seti", "Ciltli baskı", "Türkçe çeviri", "Özel kutu"]
    },
    {
        id: 13,
        name: "Not Defteri Seti",
        category: "kitap",
        price: 149,
        oldPrice: 199,
        image: "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=400",
        description: "Kaliteli kağıt, şık tasarım. Notlarınız için ideal.",
        specs: ["3 adet defter", "Çizgili sayfalar", "Sert kapak", "Çoklu renk"]
    },
    {
        id: 14,
        name: "Yüz Kremi Seti",
        category: "kozmetik",
        price: 399,
        oldPrice: 549,
        image: "https://images.unsplash.com/photo-1556229010-6c3f2c9ca5f8?w=400",
        description: "Doğal içerikli, cilt bakım seti. Nemlendirici ve temizleyici.",
        specs: ["Doğal içerikler", "Hipoalerjenik", "3 ürün seti", "Tüm cilt tipleri"]
    },
    {
        id: 15,
        name: "Parfüm",
        category: "kozmetik",
        price: 799,
        oldPrice: 999,
        image: "https://images.unsplash.com/photo-1541643600914-78b084683601?w=400",
        description: "Zarif ve kalıcı koku. Günlük kullanım için ideal.",
        specs: ["100ml", "EDT", "Uzun süreli koku", "Şık ambalaj"]
    }
];

// Get product by ID
function getProductById(id) {
    return products.find(product => product.id === parseInt(id));
}

// Get products by category
function getProductsByCategory(category) {
    if (category === 'all') {
        return products;
    }
    return products.filter(product => product.category === category);
}

// Format price
function formatPrice(price) {
    return new Intl.NumberFormat('tr-TR', {
        style: 'currency',
        currency: 'TRY',
        minimumFractionDigits: 2
    }).format(price);
}
