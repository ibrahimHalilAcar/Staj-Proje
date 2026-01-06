// Şu anda sürüklenen kartı saklamak için
let draggedCard = null;
let cardIdCounter = 3; // Mevcut kartlar 1, 2, 3 olduğu için 3'ten başlatıyoruz

function updateCounts() {
  const todoZone = document.getElementById("todoZone");
  const doingZone = document.getElementById("doingZone");
  const doneZone = document.getElementById("doneZone");

  const todoCount = todoZone.querySelectorAll(".card").length;
  const doingCount = doingZone.querySelectorAll(".card").length;
  const doneCount = doneZone.querySelectorAll(".card").length;

  document.getElementById("todoCount").textContent = todoCount;
  document.getElementById("doingCount").textContent = doingCount;
  document.getElementById("doneCount").textContent = doneCount;
}

function handleDragStart(event) {
  draggedCard = event.target;
  event.target.classList.add("dragging");

  // Kartı tanımlamak için veri ayarla (metin veya id kullanılabilir)
  event.dataTransfer.setData("text/plain", event.target.dataset.id || "");

  // Sürükleme sırasında gösterilen varsayılan görseli özelleştirmemek için:
  event.dataTransfer.effectAllowed = "move";
}

function handleDragEnd(event) {
  event.target.classList.remove("dragging");
  draggedCard = null;
}

function handleDragOver(event) {
  // Varsayılan davranışı engellemezsek drop olayı çalışmaz
  event.preventDefault();
  event.dataTransfer.dropEffect = "move";
}

function handleDragEnter(event) {
  const dropZone = event.target.classList.contains("drop-zone")
    ? event.target
    : event.target.closest(".drop-zone");

  if (dropZone) {
    dropZone.classList.add("drag-over");
  }
}

function handleDragLeave(event) {
  const dropZone = event.target.classList.contains("drop-zone")
    ? event.target
    : event.target.closest(".drop-zone");

  if (dropZone) {
    dropZone.classList.remove("drag-over");
  }
}

function handleDrop(event) {
  event.preventDefault();

  const dropZone = event.target.classList.contains("drop-zone")
    ? event.target
    : event.target.closest(".drop-zone");

  if (!dropZone || !draggedCard) return;

  dropZone.classList.remove("drag-over");

  // Placeholder metnini kaldır
  const placeholder = dropZone.querySelector(".placeholder-text");
  if (placeholder) {
    placeholder.remove();
  }

  // Kartı yeni alana ekle
  dropZone.appendChild(draggedCard);

  // Sayaçları güncelle
  updateCounts();
}

// Yeni kart ekleme fonksiyonu
function addNewCard() {
  const todoZone = document.getElementById("todoZone");
  cardIdCounter++;
  
  const cardText = prompt("Yeni görev adını girin:", `Kart ${cardIdCounter} - Yeni görev`);
  
  if (cardText && cardText.trim() !== "") {
    const newCard = document.createElement("div");
    newCard.className = "card";
    newCard.draggable = true;
    newCard.dataset.id = cardIdCounter;
    
    newCard.innerHTML = `
      <span class="card-text">${cardText.trim()}</span>
      <button class="delete-btn" onclick="deleteCard(this)">×</button>
    `;
    
    // Placeholder metnini kaldır
    const placeholder = todoZone.querySelector(".placeholder-text");
    if (placeholder) {
      placeholder.remove();
    }
    
    todoZone.appendChild(newCard);
    
    // Yeni karta event listener'ları ekle
    newCard.addEventListener("dragstart", handleDragStart);
    newCard.addEventListener("dragend", handleDragEnd);
    
    updateCounts();
  }
}

// Kart silme fonksiyonu
function deleteCard(button) {
  const card = button.closest(".card");
  const dropZone = card.closest(".drop-zone");
  
  if (confirm("Bu kartı silmek istediğinize emin misiniz?")) {
    card.remove();
    
    // Eğer drop zone boşaldıysa placeholder ekle
    if (dropZone && dropZone.id === "todoZone" && dropZone.querySelectorAll(".card").length === 0) {
      // Yapılacak sütunu için placeholder gerekmez, boş kalabilir
    } else if (dropZone && dropZone.id === "doingZone" && dropZone.querySelectorAll(".card").length === 0) {
      dropZone.innerHTML = '<span class="placeholder-text">Üzerinde çalışılan kartlar</span>';
    } else if (dropZone && dropZone.id === "doneZone" && dropZone.querySelectorAll(".card").length === 0) {
      dropZone.innerHTML = '<span class="placeholder-text">Tamamlanan kartlar</span>';
    }
    
    updateCounts();
  }
}

// Başlangıç halini yeniden oluşturmak için
function resetBoard() {
  const todoZone = document.getElementById("todoZone");
  const doingZone = document.getElementById("doingZone");
  const doneZone = document.getElementById("doneZone");

  // Tüm kartları topla
  const allCards = document.querySelectorAll(".card");

  // Yapılacak sütununu temizle
  todoZone.innerHTML = "";

  // Kartları id sırasına göre tekrar ekle
  const sortedCards = Array.from(allCards).sort(
    (a, b) => Number(a.dataset.id) - Number(b.dataset.id)
  );

  sortedCards.forEach((card) => {
    todoZone.appendChild(card);
  });

  // Diğer sütunlara placeholder metnini geri ekle
  doingZone.innerHTML =
    '<span class="placeholder-text">Üzerinde çalışılan kartlar</span>';
  doneZone.innerHTML =
    '<span class="placeholder-text">Tamamlanan kartlar</span>';

  updateCounts();
}

// Sayfa yüklendiğinde event listener'ları bağla
document.addEventListener("DOMContentLoaded", () => {
  const cards = document.querySelectorAll(".card[draggable='true']");
  const dropZones = document.querySelectorAll(".drop-zone");
  const resetButton = document.getElementById("resetBoard");
  const addTaskButton = document.getElementById("addTaskBtn");

  cards.forEach((card) => {
    card.addEventListener("dragstart", handleDragStart);
    card.addEventListener("dragend", handleDragEnd);
  });

  dropZones.forEach((zone) => {
    zone.addEventListener("dragover", handleDragOver);
    zone.addEventListener("dragenter", handleDragEnter);
    zone.addEventListener("dragleave", handleDragLeave);
    zone.addEventListener("drop", handleDrop);
  });

  resetButton.addEventListener("click", resetBoard);
  addTaskButton.addEventListener("click", addNewCard);

  // İlk açılışta sayaçlar doğru olsun
  updateCounts();
});

