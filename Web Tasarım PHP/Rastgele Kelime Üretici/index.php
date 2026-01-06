<?php
// Kelime listesi
$kelimeler = [
    "Bilgisayar",
    "Programlama",
    "Yazılım",
    "Geliştirme",
    "Tasarım",
    "Web",
    "Mobil",
    "Veritabanı",
    "Algoritma",
    "Framework",
    "Kütüphane",
    "API",
    "Sunucu",
    "İstemci",
    "Arayüz",
    "Backend",
    "Frontend",
    "JavaScript",
    "PHP",
    "Python",
    "Java",
    "HTML",
    "CSS",
    "React",
    "Vue",
    "Angular",
    "Node.js",
    "MySQL",
    "MongoDB",
    "Git"
];

// Rastgele bir kelime seç
$rastgeleIndex = array_rand($kelimeler);
$secilenKelime = $kelimeler[$rastgeleIndex];
?>

<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Rastgele Kelime Üretici</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 20px;
        }

        .container {
            width: 100%;
            max-width: 600px;
        }

        .card {
            background: white;
            border-radius: 20px;
            padding: 40px;
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
            text-align: center;
            animation: fadeIn 0.5s ease-in;
        }

        @keyframes fadeIn {
            from {
                opacity: 0;
                transform: translateY(-20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        h1 {
            color: #333;
            margin-bottom: 30px;
            font-size: 2rem;
            font-weight: 700;
        }

        .word-display {
            margin: 40px 0;
        }

        .word-box {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 15px;
            padding: 50px 30px;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.4);
            transition: transform 0.3s ease;
        }

        .word-box:hover {
            transform: scale(1.02);
        }

        .word {
            font-size: 3rem;
            font-weight: bold;
            color: white;
            text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.2);
            letter-spacing: 2px;
            animation: pulse 2s ease-in-out infinite;
        }

        @keyframes pulse {
            0%, 100% {
                transform: scale(1);
            }
            50% {
                transform: scale(1.05);
            }
        }

        .refresh-btn {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
            padding: 15px 40px;
            font-size: 1.1rem;
            font-weight: 600;
            border-radius: 50px;
            cursor: pointer;
            transition: all 0.3s ease;
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
            margin-top: 20px;
        }

        .refresh-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 20px rgba(102, 126, 234, 0.6);
        }

        .refresh-btn:active {
            transform: translateY(0);
        }

        .info {
            margin-top: 30px;
            color: #666;
            font-size: 0.9rem;
        }

        .info p {
            margin: 5px 0;
        }

        .count {
            font-weight: 600;
            color: #667eea;
            margin-top: 10px;
        }

        @media (max-width: 600px) {
            .card {
                padding: 30px 20px;
            }
            
            h1 {
                font-size: 1.5rem;
            }
            
            .word {
                font-size: 2rem;
            }
            
            .refresh-btn {
                padding: 12px 30px;
                font-size: 1rem;
            }
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="card">
            <h1>🎲 Rastgele Kelime Üretici</h1>
            <div class="word-display">
                <div class="word-box">
                    <p class="word"><?php echo htmlspecialchars($secilenKelime); ?></p>
                </div>
            </div>
            
            <button onclick="window.location.reload()" class="refresh-btn">
                🔄 Yeni Kelime
            </button>
            
            <div class="info">
                <p>Sayfayı yenileyerek yeni bir kelime görebilirsiniz</p>
                <p class="count">Toplam <?php echo count($kelimeler); ?> kelime</p>
            </div>
        </div>
    </div>
</body>
</html>
