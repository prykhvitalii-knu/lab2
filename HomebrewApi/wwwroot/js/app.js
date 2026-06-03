const uri = 'api/BeerStyles';
let beerStyles = [];

// Отримати всі стилі
function getBeerStyles() {
    fetch(uri)
        .then(response => response.json())
        .then(data => _displayBeerStyles(data))
        .catch(error => console.error('Помилка отримання стилів:', error));
}

// Додати новий стиль
function addBeerStyle() {
    const addNameTextbox = document.getElementById('add-name');
    const addDescTextbox = document.getElementById('add-description');

    const style = {
        name: addNameTextbox.value.trim(),
        description: addDescTextbox.value.trim()
    };

    fetch(uri, {
        method: 'POST',
        headers: {
            'Accept': 'application/json',
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(style)
    })
    .then(async response => {
        if (!response.ok) {
            // Виводимо наше кастомне повідомлення про унікальність
            const errorText = await response.text();
            alert(errorText);
            throw new Error(errorText);
        }
        return response.json();
    })
    .then(() => {
        getBeerStyles();
        addNameTextbox.value = '';
        addDescTextbox.value = '';
    })
    .catch(error => console.error('Помилка додавання:', error));
}

// Видалити стиль
function deleteBeerStyle(id) {
    if (!confirm("Ви впевнені, що хочете видалити цей стиль?")) return;

    fetch(`${uri}/${id}`, {
        method: 'DELETE'
    })
    .then(() => getBeerStyles())
    .catch(error => console.error('Помилка видалення:', error));
}

// Показати форму редагування
function displayEditForm(id) {
    const style = beerStyles.find(s => s.id === id);
    if (!style) return;

    document.getElementById('edit-id').value = style.id;
    document.getElementById('edit-name').value = style.name;
    document.getElementById('edit-description').value = style.description || '';
    document.getElementById('editStyle').style.display = 'block';
}

// Оновити стиль (PUT)
function updateBeerStyle() {
    const styleId = document.getElementById('edit-id').value;
    const style = {
        id: parseInt(styleId, 10),
        name: document.getElementById('edit-name').value.trim(),
        description: document.getElementById('edit-description').value.trim()
    };

    fetch(`${uri}/${styleId}`, {
        method: 'PUT',
        headers: {
            'Accept': 'application/json',
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(style)
    })
    .then(() => getBeerStyles())
    .catch(error => console.error('Помилка оновлення:', error));

    closeInput();
    return false;
}

// Сховати форму редагування
function closeInput() {
    document.getElementById('editStyle').style.display = 'none';
}

// Рендер таблиці
function _displayBeerStyles(data) {
    const tBody = document.getElementById('beerStyles');
    tBody.innerHTML = '';

    data.forEach(style => {
        let tr = tBody.insertRow();
        
        let td1 = tr.insertCell(0);
        td1.appendChild(document.createTextNode(style.name));

        let td2 = tr.insertCell(1);
        td2.appendChild(document.createTextNode(style.description || '—'));

        let td3 = tr.insertCell(2);
        
        let editButton = document.createElement('button');
        editButton.innerText = 'Редагувати';
        editButton.style.marginRight = '5px';
        editButton.onclick = () => displayEditForm(style.id);
        td3.appendChild(editButton);

        let deleteButton = document.createElement('button');
        deleteButton.innerText = 'Видалити';
        deleteButton.style.backgroundColor = '#e74c3c';
        deleteButton.onclick = () => deleteBeerStyle(style.id);
        td3.appendChild(deleteButton);
    });

    beerStyles = data;
}