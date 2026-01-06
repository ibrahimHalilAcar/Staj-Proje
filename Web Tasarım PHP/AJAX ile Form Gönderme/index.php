<?php
/**
 * AJAX ile Form Gönderme - Ana Sayfa
 * Tüm HTML, CSS ve JavaScript bu PHP dosyasında
 */
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>AJAX ile Form Gönderme - PHP</title>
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
            background: white;
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
            padding: 40px;
            max-width: 650px;
            width: 100%;
            animation: fadeIn 0.5s ease;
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
            text-align: center;
            margin-bottom: 10px;
            font-size: 2.2em;
        }

        .subtitle {
            text-align: center;
            color: #666;
            margin-bottom: 30px;
            font-size: 0.95em;
        }

        .form-wrapper {
            margin-top: 20px;
        }

        .form-group {
            margin-bottom: 20px;
        }

        .form-group label {
            display: block;
            margin-bottom: 8px;
            color: #555;
            font-weight: 600;
            font-size: 14px;
        }

        .required {
            color: #e74c3c;
        }

        .form-group input,
        .form-group textarea {
            width: 100%;
            padding: 14px;
            border: 2px solid #e0e0e0;
            border-radius: 10px;
            font-size: 16px;
            font-family: inherit;
            transition: all 0.3s ease;
            background-color: #f9f9f9;
        }

        .form-group input:focus,
        .form-group textarea:focus {
            outline: none;
            border-color: #667eea;
            background-color: white;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }

        .form-group textarea {
            resize: vertical;
            min-height: 120px;
        }

        button[type="submit"] {
            width: 100%;
            padding: 16px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
            border-radius: 10px;
            font-size: 18px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            position: relative;
            overflow: hidden;
        }

        button[type="submit"]:hover:not(:disabled) {
            transform: translateY(-2px);
            box-shadow: 0 8px 20px rgba(102, 126, 234, 0.4);
        }

        button[type="submit"]:active:not(:disabled) {
            transform: translateY(0);
        }

        button[type="submit"]:disabled {
            opacity: 0.7;
            cursor: not-allowed;
            transform: none;
        }

        .btn-loader {
            display: inline-block;
            width: 20px;
            height: 20px;
            border: 3px solid rgba(255, 255, 255, 0.3);
            border-radius: 50%;
            border-top-color: white;
            animation: spin 0.8s linear infinite;
            vertical-align: middle;
            margin-right: 10px;
        }

        @keyframes spin {
            to {
                transform: rotate(360deg);
            }
        }

        .response-message {
            margin-top: 20px;
            padding: 16px 20px;
            border-radius: 10px;
            text-align: center;
            font-weight: 500;
            display: none;
            animation: slideIn 0.4s ease;
            line-height: 1.6;
        }

        .response-message.show {
            display: block;
        }

        .response-message.success {
            background-color: #d4edda;
            color: #155724;
            border: 2px solid #c3e6cb;
        }

        .response-message.error {
            background-color: #f8d7da;
            color: #721c24;
            border: 2px solid #f5c6cb;
        }

        @keyframes slideIn {
            from {
                opacity: 0;
                transform: translateY(-10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        @media (max-width: 768px) {
            .container {
                padding: 25px;
                border-radius: 15px;
            }
            
            h1 {
                font-size: 1.8em;
            }
            
            .form-group input,
            .form-group textarea {
                padding: 12px;
                font-size: 15px;
            }
            
            button[type="submit"] {
                padding: 14px;
                font-size: 16px;
            }
        }
    </style>
</head>
<body>
    <div class="container">
        <h1>📝 AJAX ile Form Gönderme</h1>
        <p class="subtitle">PHP Backend ile Form İşleme</p>
        
        <div class="form-wrapper">
            <form id="contactForm">
                <div class="form-group">
                    <label for="name">Ad Soyad <span class="required">*</span></label>
                    <input type="text" id="name" name="name" placeholder="Adınız ve soyadınız" required>
                </div>
                
                <div class="form-group">
                    <label for="email">E-posta <span class="required">*</span></label>
                    <input type="email" id="email" name="email" placeholder="ornek@email.com" required>
                </div>
                
                <div class="form-group">
                    <label for="phone">Telefon</label>
                    <input type="tel" id="phone" name="phone" placeholder="0555 123 45 67">
                </div>
                
                <div class="form-group">
                    <label for="subject">Konu <span class="required">*</span></label>
                    <input type="text" id="subject" name="subject" placeholder="Mesaj konusu" required>
                </div>
                
                <div class="form-group">
                    <label for="message">Mesaj <span class="required">*</span></label>
                    <textarea id="message" name="message" rows="6" placeholder="Mesajınızı buraya yazın..." required></textarea>
                </div>
                
                <button type="submit" id="submitBtn">
                    <span class="btn-text">Gönder</span>
                    <span class="btn-loader" style="display: none;"></span>
                </button>
            </form>
            
            <div id="responseMessage" class="response-message"></div>
        </div>
    </div>

    <script>
        /**
         * AJAX Form Gönderme - PHP Backend ile
         * Saf JavaScript kullanarak form gönderimi
         */
        document.addEventListener('DOMContentLoaded', function() {
            const form = document.getElementById('contactForm');
            const submitBtn = document.getElementById('submitBtn');
            const btnText = submitBtn.querySelector('.btn-text');
            const btnLoader = submitBtn.querySelector('.btn-loader');
            const responseMessage = document.getElementById('responseMessage');
            
            // Form gönderme event listener
            form.addEventListener('submit', function(e) {
                e.preventDefault();
                
                // Form verilerini topla
                const formData = new FormData(form);
                
                // Butonu devre dışı bırak ve loading göster
                setLoadingState(true);
                
                // Mesaj alanını temizle
                hideMessage();
                
                // AJAX isteği gönder
                sendFormData(formData);
            });
            
            /**
             * Form verilerini PHP'ye gönder
             */
            function sendFormData(formData) {
                const xhr = new XMLHttpRequest();
                
                xhr.open('POST', 'process.php', true);
                
                xhr.onload = function() {
                    setLoadingState(false);
                    
                    if (xhr.status >= 200 && xhr.status < 300) {
                        try {
                            const response = JSON.parse(xhr.responseText);
                            handleResponse(response);
                        } catch (e) {
                            showMessage('Yanıt işlenirken bir hata oluştu: ' + e.message, 'error');
                            console.error('JSON Parse Error:', e);
                        }
                    } else {
                        showMessage('Sunucu hatası oluştu. Lütfen tekrar deneyin.', 'error');
                        console.error('HTTP Error:', xhr.status);
                    }
                };
                
                xhr.onerror = function() {
                    setLoadingState(false);
                    showMessage('Bağlantı hatası oluştu. İnternet bağlantınızı kontrol edin.', 'error');
                    console.error('Network Error');
                };
                
                xhr.ontimeout = function() {
                    setLoadingState(false);
                    showMessage('İstek zaman aşımına uğradı. Lütfen tekrar deneyin.', 'error');
                };
                
                // Timeout ayarla (30 saniye)
                xhr.timeout = 30000;
                
                // İsteği gönder
                xhr.send(formData);
            }
            
            /**
             * PHP'den dönen yanıtı işle
             */
            function handleResponse(response) {
                if (response.success) {
                    showMessage(response.message, 'success');
                    form.reset(); // Formu temizle
                    
                    // Başarılı mesajda ek bilgileri konsola yazdır
                    if (response.data) {
                        console.log('Form başarıyla gönderildi:', response.data);
                    }
                } else {
                    showMessage(response.message, 'error');
                    
                    // Hata detaylarını konsola yazdır
                    if (response.errors) {
                        console.error('Form hataları:', response.errors);
                    }
                }
            }
            
            /**
             * Loading durumunu ayarla
             */
            function setLoadingState(isLoading) {
                submitBtn.disabled = isLoading;
                
                if (isLoading) {
                    btnText.textContent = 'Gönderiliyor...';
                    btnLoader.style.display = 'inline-block';
                } else {
                    btnText.textContent = 'Gönder';
                    btnLoader.style.display = 'none';
                }
            }
            
            /**
             * Mesaj göster
             */
            function showMessage(message, type) {
                responseMessage.textContent = message;
                responseMessage.className = 'response-message show ' + type;
                
                // Başarılı mesajda 5 saniye sonra otomatik gizle
                if (type === 'success') {
                    setTimeout(function() {
                        hideMessage();
                    }, 5000);
                }
            }
            
            /**
             * Mesajı gizle
             */
            function hideMessage() {
                responseMessage.classList.remove('show');
                responseMessage.textContent = '';
            }
            
            // Form alanları için real-time validasyon
            const inputs = form.querySelectorAll('input, textarea');
            inputs.forEach(function(input) {
                input.addEventListener('blur', function() {
                    if (input.hasAttribute('required') && !input.value.trim()) {
                        input.style.borderColor = '#e74c3c';
                    } else {
                        input.style.borderColor = '#e0e0e0';
                    }
                });
                
                input.addEventListener('input', function() {
                    if (input.style.borderColor === 'rgb(231, 76, 60)') {
                        input.style.borderColor = '#e0e0e0';
                    }
                });
            });
        });
    </script>
</body>
</html>

