import random

def tek_zar_at():
    """Tek bir zar atar ve sonucu döndürür."""
    zar = random.randint(1, 6)
    print(f"\n🎲 Zar sonucu: {zar}")
    return zar

def cift_zar_at():
    """İki zar atar ve sonuçların toplamını gösterir."""
    zar1 = random.randint(1, 6)
    zar2 = random.randint(1, 6)
    toplam = zar1 + zar2
    
    print(f"\n🎲 İlk zar: {zar1}")
    print(f"🎲 İkinci zar: {zar2}")
    print(f"📊 Toplam: {toplam}")
    
    return zar1, zar2, toplam

def menu_goster():
    """Ana menüyü gösterir."""
    print("\n" + "="*40)
    print("      ZAR ATMA SİMÜLATÖRÜ")
    print("="*40)
    print("1. Tek zar at")
    print("2. Çift zar at (toplam göster)")
    print("3. Çıkış")
    print("="*40)

def main():
    """Ana program döngüsü."""
    print("Zar Atma Simülatörüne Hoş Geldiniz!")
    
    while True:
        menu_goster()
        secim = input("\nSeçiminizi yapın (1-3): ").strip()
        
        if secim == "1":
            tek_zar_at()
        elif secim == "2":
            cift_zar_at()
        elif secim == "3":
            print("\nÇıkılıyor... İyi günler!")
            break
        else:
            print("\n❌ Geçersiz seçim! Lütfen 1, 2 veya 3 girin.")
        
        # Devam etmek isteyip istemediğini sor
        if secim in ["1", "2"]:
            devam = input("\nDevam etmek ister misiniz? (e/h): ").strip().lower()
            if devam != "e":
                print("\nÇıkılıyor... İyi günler!")
                break

if __name__ == "__main__":
    main()

