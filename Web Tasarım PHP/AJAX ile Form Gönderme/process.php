<?php
/**
 * AJAX Form İşleme Script'i - PHP
 * Form verilerini alır, doğrular, kaydeder ve JSON yanıt döner
 */

// JSON header ayarları
header('Content-Type: application/json; charset=utf-8');

// CORS ayarları (geliştirme için)
header('Access-Control-Allow-Origin: *');
header('Access-Control-Allow-Methods: POST, OPTIONS');
header('Access-Control-Allow-Headers: Content-Type');

// OPTIONS isteği için hızlı yanıt
if ($_SERVER['REQUEST_METHOD'] === 'OPTIONS') {
    http_response_code(200);
    exit;
}

// Sadece POST isteklerini kabul et
if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    http_response_code(405);
    echo json_encode([
        'success' => false,
        'message' => 'Sadece POST istekleri kabul edilir.'
    ], JSON_UNESCAPED_UNICODE);
    exit;
}

// Form verilerini al ve temizle
$name = isset($_POST['name']) ? trim($_POST['name']) : '';
$email = isset($_POST['email']) ? trim($_POST['email']) : '';
$phone = isset($_POST['phone']) ? trim($_POST['phone']) : '';
$subject = isset($_POST['subject']) ? trim($_POST['subject']) : '';
$message = isset($_POST['message']) ? trim($_POST['message']) : '';

// Hata dizisi
$errors = [];

// Validasyon işlemleri - PHP ile
if (empty($name)) {
    $errors[] = 'Ad Soyad alanı zorunludur.';
} elseif (strlen($name) < 3) {
    $errors[] = 'Ad Soyad en az 3 karakter olmalıdır.';
} elseif (strlen($name) > 100) {
    $errors[] = 'Ad Soyad en fazla 100 karakter olabilir.';
} elseif (!preg_match("/^[a-zA-ZçğıöşüÇĞIİÖŞÜ\s]+$/u", $name)) {
    $errors[] = 'Ad Soyad sadece harf içerebilir.';
}

if (empty($email)) {
    $errors[] = 'E-posta alanı zorunludur.';
} elseif (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
    $errors[] = 'Geçerli bir e-posta adresi giriniz.';
} elseif (strlen($email) > 255) {
    $errors[] = 'E-posta adresi çok uzun.';
}

if (!empty($phone)) {
    // Telefon numarası temizleme (sadece rakamlar)
    $phone = preg_replace('/[^0-9]/', '', $phone);
    if (strlen($phone) < 10 || strlen($phone) > 15) {
        $errors[] = 'Geçerli bir telefon numarası giriniz (10-15 rakam).';
    }
}

if (empty($subject)) {
    $errors[] = 'Konu alanı zorunludur.';
} elseif (strlen($subject) < 3) {
    $errors[] = 'Konu en az 3 karakter olmalıdır.';
} elseif (strlen($subject) > 200) {
    $errors[] = 'Konu en fazla 200 karakter olabilir.';
}

if (empty($message)) {
    $errors[] = 'Mesaj alanı zorunludur.';
} elseif (strlen($message) < 10) {
    $errors[] = 'Mesaj en az 10 karakter olmalıdır.';
} elseif (strlen($message) > 2000) {
    $errors[] = 'Mesaj en fazla 2000 karakter olabilir.';
}

// Hata varsa döndür
if (!empty($errors)) {
    http_response_code(400);
    echo json_encode([
        'success' => false,
        'message' => implode(' ', $errors),
        'errors' => $errors
    ], JSON_UNESCAPED_UNICODE);
    exit;
}

// Güvenlik: XSS koruması için HTML karakterlerini temizle
$name = htmlspecialchars($name, ENT_QUOTES, 'UTF-8');
$email = htmlspecialchars($email, ENT_QUOTES, 'UTF-8');
$phone = htmlspecialchars($phone, ENT_QUOTES, 'UTF-8');
$subject = htmlspecialchars($subject, ENT_QUOTES, 'UTF-8');
$message = htmlspecialchars($message, ENT_QUOTES, 'UTF-8');

// PHP ile dosyaya kaydetme işlemi
$logFile = 'form_submissions.txt';
$timestamp = date('Y-m-d H:i:s');
$ipAddress = $_SERVER['REMOTE_ADDR'] ?? 'Bilinmiyor';

// Log formatı
$logEntry = "========================================\n";
$logEntry .= "Tarih: $timestamp\n";
$logEntry .= "IP Adresi: $ipAddress\n";
$logEntry .= "Ad Soyad: $name\n";
$logEntry .= "E-posta: $email\n";
$logEntry .= "Telefon: " . (!empty($phone) ? $phone : 'Belirtilmemiş') . "\n";
$logEntry .= "Konu: $subject\n";
$logEntry .= "Mesaj: $message\n";
$logEntry .= "========================================\n\n";

// PHP ile dosyaya yazma (hata kontrolü ile)
$logSuccess = false;
try {
    if (file_put_contents($logFile, $logEntry, FILE_APPEND | LOCK_EX) !== false) {
        $logSuccess = true;
    } else {
        error_log("Form kaydı yazılamadı: $logFile");
    }
} catch (Exception $e) {
    error_log("Form kaydı hatası: " . $e->getMessage());
}

// Başarılı yanıt - PHP JSON çıktısı
http_response_code(200);
echo json_encode([
    'success' => true,
    'message' => 'Başarılı! Formunuz PHP tarafında işlendi ve kaydedildi. En kısa sürede size dönüş yapacağız.',
    'data' => [
        'name' => $name,
        'email' => $email,
        'phone' => !empty($phone) ? $phone : 'Belirtilmemiş',
        'subject' => $subject,
        'message' => $message,
        'timestamp' => $timestamp,
        'ip_address' => $ipAddress,
        'saved_to_file' => $logSuccess
    ]
], JSON_UNESCAPED_UNICODE | JSON_PRETTY_PRINT);
?>
