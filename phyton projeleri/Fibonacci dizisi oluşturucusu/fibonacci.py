"""
Fibonacci Dizisi Oluşturucu
Hem döngüsel (iteratif) hem de özyineli (recursive) yöntemlerle Fibonacci dizisi oluşturur.
"""

import time
from typing import List


def fibonacci_iteratif(n: int) -> List[int]:
    """
    Döngüsel (iteratif) yöntemle Fibonacci dizisi oluşturur.
    
    Args:
        n: Oluşturulacak eleman sayısı
    
    Returns:
        Fibonacci dizisi listesi
    """
    if n <= 0:
        return []
    elif n == 1:
        return [0]
    elif n == 2:
        return [0, 1]
    
    fib_list = [0, 1]
    for i in range(2, n):
        fib_list.append(fib_list[i-1] + fib_list[i-2])
    
    return fib_list


def fibonacci_recursive_single(n: int) -> int:
    """
    Özyineli yöntemle n. Fibonacci sayısını hesaplar.
    
    Args:
        n: Hesaplanacak Fibonacci sayısının indeksi (0'dan başlar)
    
    Returns:
        n. Fibonacci sayısı
    """
    if n <= 0:
        return 0
    elif n == 1:
        return 1
    else:
        return fibonacci_recursive_single(n-1) + fibonacci_recursive_single(n-2)


def fibonacci_recursive_list(n: int) -> List[int]:
    """
    Özyineli yöntemle Fibonacci dizisi oluşturur.
    
    Args:
        n: Oluşturulacak eleman sayısı
    
    Returns:
        Fibonacci dizisi listesi
    """
    if n <= 0:
        return []
    
    fib_list = []
    for i in range(n):
        fib_list.append(fibonacci_recursive_single(i))
    
    return fib_list


def fibonacci_recursive_optimized(n: int, memo: dict = None) -> List[int]:
    """
    Bellek kullanarak optimize edilmiş özyineli yöntemle Fibonacci dizisi oluşturur.
    
    Args:
        n: Oluşturulacak eleman sayısı
        memo: Bellek (cache) sözlüğü
    
    Returns:
        Fibonacci dizisi listesi
    """
    if memo is None:
        memo = {}
    
    def fib_memoized(k: int) -> int:
        if k in memo:
            return memo[k]
        if k <= 0:
            return 0
        elif k == 1:
            return 1
        else:
            memo[k] = fib_memoized(k-1) + fib_memoized(k-2)
            return memo[k]
    
    fib_list = []
    for i in range(n):
        fib_list.append(fib_memoized(i))
    
    return fib_list


def performans_karsilastir(n: int):
    """
    Farklı yöntemlerin performansını karşılaştırır.
    
    Args:
        n: Test edilecek eleman sayısı
    """
    print(f"\n{'='*60}")
    print(f"PERFORMANS KARŞILAŞTIRMASI ({n} eleman için)")
    print(f"{'='*60}\n")
    
    # İteratif yöntem
    start_time = time.time()
    iteratif_sonuc = fibonacci_iteratif(n)
    iteratif_sure = time.time() - start_time
    
    # Optimize edilmiş özyineli yöntem
    start_time = time.time()
    optimized_sonuc = fibonacci_recursive_optimized(n)
    optimized_sure = time.time() - start_time
    
    # Basit özyineli yöntem (sadece küçük sayılar için)
    if n <= 30:
        start_time = time.time()
        recursive_sonuc = fibonacci_recursive_list(n)
        recursive_sure = time.time() - start_time
    else:
        recursive_sonuc = None
        recursive_sure = None
    
    print(f"📊 İteratif (Döngüsel) Yöntem:")
    print(f"   Süre: {iteratif_sure*1000:.4f} milisaniye")
    print(f"   Sonuç: {iteratif_sonuc[:10]}{'...' if len(iteratif_sonuc) > 10 else ''}")
    
    print(f"\n📊 Optimize Edilmiş Özyineli Yöntem:")
    print(f"   Süre: {optimized_sure*1000:.4f} milisaniye")
    print(f"   Sonuç: {optimized_sonuc[:10]}{'...' if len(optimized_sonuc) > 10 else ''}")
    
    if recursive_sonuc is not None:
        print(f"\n📊 Basit Özyineli Yöntem:")
        print(f"   Süre: {recursive_sure*1000:.4f} milisaniye")
        print(f"   Sonuç: {recursive_sonuc[:10]}{'...' if len(recursive_sonuc) > 10 else ''}")
        print(f"\n   ⚠️  Not: Basit özyineli yöntem büyük sayılar için çok yavaştır!")
    
    print(f"\n{'='*60}\n")


def main():
    """
    Ana program fonksiyonu - kullanıcı arayüzü
    """
    print("="*60)
    print(" "*15 + "FİBONACCİ DİZİSİ OLUŞTURUCU")
    print("="*60)
    print("\nBu program Fibonacci dizisini oluşturur ve")
    print("farklı algoritmaların performansını karşılaştırır.\n")
    
    while True:
        try:
            print("-"*60)
            n = input("Kaç elemanlı Fibonacci dizisi oluşturmak istersiniz? (Çıkmak için 'q'): ")
            
            if n.lower() == 'q':
                print("\nProgramdan çıkılıyor...")
                break
            
            n = int(n)
            
            if n < 0:
                print("❌ Lütfen pozitif bir sayı girin!")
                continue
            
            if n == 0:
                print("❌ Fibonacci dizisi boş olamaz!")
                continue
            
            # Kullanıcıya yöntem seçeneği sun
            print("\nHangi yöntemi kullanmak istersiniz?")
            print("1. İteratif (Döngüsel) - Hızlı ve önerilen")
            print("2. Özyineli (Recursive) - Eğitim amaçlı")
            print("3. Optimize Edilmiş Özyineli - Hızlı özyineli")
            print("4. Tümünü Karşılaştır - Performans analizi")
            
            secim = input("\nSeçiminiz (1-4): ").strip()
            
            print("\n" + "="*60)
            print(f"FİBONACCİ DİZİSİ ({n} eleman)")
            print("="*60)
            
            if secim == "1":
                start_time = time.time()
                sonuc = fibonacci_iteratif(n)
                sure = time.time() - start_time
                print(f"\n✅ İteratif Yöntem ile:")
                print(f"⏱️  Süre: {sure*1000:.4f} milisaniye")
                print(f"\n📋 Dizi:")
                print(sonuc)
                print(f"\n📊 Toplam {len(sonuc)} eleman")
                
            elif secim == "2":
                if n > 35:
                    print("\n⚠️  UYARI: Basit özyineli yöntem 35'ten fazla eleman için çok yavaş olabilir!")
                    devam = input("Yine de devam etmek istiyor musunuz? (e/h): ").lower()
                    if devam != 'e':
                        continue
                
                start_time = time.time()
                sonuc = fibonacci_recursive_list(n)
                sure = time.time() - start_time
                print(f"\n✅ Özyineli Yöntem ile:")
                print(f"⏱️  Süre: {sure*1000:.4f} milisaniye")
                print(f"\n📋 Dizi:")
                print(sonuc)
                print(f"\n📊 Toplam {len(sonuc)} eleman")
                
            elif secim == "3":
                start_time = time.time()
                sonuc = fibonacci_recursive_optimized(n)
                sure = time.time() - start_time
                print(f"\n✅ Optimize Edilmiş Özyineli Yöntem ile:")
                print(f"⏱️  Süre: {sure*1000:.4f} milisaniye")
                print(f"\n📋 Dizi:")
                print(sonuc)
                print(f"\n📊 Toplam {len(sonuc)} eleman")
                
            elif secim == "4":
                performans_karsilastir(n)
                
            else:
                print("❌ Geçersiz seçim! Lütfen 1-4 arası bir sayı girin.")
                continue
            
            print("\n" + "="*60)
            
        except ValueError:
            print("❌ Lütfen geçerli bir sayı girin!")
        except KeyboardInterrupt:
            print("\n\nProgram kullanıcı tarafından durduruldu.")
            break
        except Exception as e:
            print(f"❌ Bir hata oluştu: {e}")


if __name__ == "__main__":
    main()

