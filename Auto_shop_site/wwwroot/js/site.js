// Основная функция навигации с фильтром бренда
function navigateWithUrlFilterrr(brandName) {
    sessionStorage.setItem('selectedBrand', brandName);
    window.location.href = '/';
}

// Инициализация при загрузке DOM
document.addEventListener('DOMContentLoaded', function() {
    console.log('DOM loaded, initializing car catalog...');

    initializeCatalog();
});

function initializeCatalog() {
    // Инициализация фильтров кузова
    initializeBodyTypeFilters();

    // Настройка обработчиков событий
    setupEventHandlers();

    // Проверка фильтра бренда из sessionStorage
    checkBrandFilterFromStorage();

    // Применение начальных фильтров
    setTimeout(() => {
        applyFilters();
    }, 300);
}

// Инициализация фильтров типа кузова
function initializeBodyTypeFilters() {
    console.log('Initializing body type filters...');

    const cars = document.querySelectorAll('.car-card');
    const bodyTypes = new Set();

    // Собираем уникальные типы кузова из карточек автомобилей
    cars.forEach(function(car) {
        const bodyType = car.getAttribute('data-body-type');
        if (bodyType && bodyType.trim() !== '') {
            bodyTypes.add(bodyType);
        }
    });

    console.log('Found body types:', Array.from(bodyTypes));

    // Заполняем контейнер фильтров кузова
    const bodyTypeContainer = document.getElementById('bodyTypeFilters');

    if (bodyTypeContainer && bodyTypes.size > 0) {
        let bodyTypeHTML = '';
        Array.from(bodyTypes).sort().forEach(function(type) {
            const displayName = getBodyTypeDisplayName(type);
            bodyTypeHTML += `
                <label class="filter-checkbox">
                    <input type="checkbox" value="${type}" class="body-type-filter">
                    ${displayName}
                </label>
            `;
        });
        bodyTypeContainer.innerHTML = bodyTypeHTML;
        console.log('Body type filters initialized successfully');
    } else {
        console.log('Body type container not found or no body types available');
    }
}

// Функция для получения читаемого названия типа кузова
function getBodyTypeDisplayName(type) {
    const bodyTypeNames = {
        'sedan': 'Седан',
        'suv': 'Внедорожник',
        'hatchback': 'Хэтчбек',
        'coupe': 'Купе',
        'universal': 'Универсал',
        'minivan': 'Минивэн',
        'pickup': 'Пикап',
        'convertible': 'Кабриолет',
        'crossover': 'Кроссовер',
        'liftback': 'Лифтбек',
        'wagon': 'Универсал',
        'van': 'Фургон',
        'truck': 'Грузовик'
    };
    return bodyTypeNames[type.toLowerCase()] || type;
}

// Настройка всех обработчиков событий
function setupEventHandlers() {
    console.log('Setting up event handlers...');

    // Обработчики для кнопки применения фильтров
    const applyFiltersBtn = document.getElementById('applyFilters');
    if (applyFiltersBtn) {
        applyFiltersBtn.addEventListener('click', function() {
            applyFilters();
        });
    }

    // Обработчики для кнопки сброса фильтров
    const clearFiltersBtn = document.querySelector('.btn-clear-filters');
    if (clearFiltersBtn) {
        clearFiltersBtn.addEventListener('click', function() {
            clearFilters();
        });
    }

    // Обработчики для селекта сортировки
    const sortSelect = document.getElementById('sortSelect');
    if (sortSelect) {
        sortSelect.addEventListener('change', function() {
            sortCars(this.value);
        });
    }

    // Обработчики для избранного
    document.querySelectorAll('.btn-favorite').forEach(function(btn) {
        btn.addEventListener('click', function() {
            this.classList.toggle('active');
            this.innerHTML = this.classList.contains('active') ? '❤' : '♥';
        });
    });

    // Автоматическая фильтрация при изменении чекбоксов
    activateCheckboxFiltering();

    // Автоматическая фильтрация при вводе в числовые поля
    activateInputFiltering();

    // Фильтрация по нажатию Enter
    activateEnterFiltering();
}

// Автоматическая фильтрация при изменении чекбоксов
function activateCheckboxFiltering() {
    const checkboxes = document.querySelectorAll('input[type="checkbox"]');
    checkboxes.forEach(function(checkbox) {
        checkbox.addEventListener('change', function() {
            applyFilters();
        });
    });
}

// Автоматическая фильтрация при вводе в числовые поля
function activateInputFiltering() {
    const numberInputs = document.querySelectorAll('input[type="number"]');
    numberInputs.forEach(function(input) {
        input.addEventListener('input', function() {
            // Задержка для избежания частых вызовов при быстром вводе
            clearTimeout(this.filterTimeout);
            this.filterTimeout = setTimeout(() => {
                applyFilters();
            }, 500);
        });
    });
}

// Фильтрация по нажатию Enter
function activateEnterFiltering() {
    const inputs = document.querySelectorAll('input[type="number"]');
    inputs.forEach(function(input) {
        input.addEventListener('keydown', function(e) {
            if (e.key === 'Enter') {
                e.preventDefault();
                applyFilters();
            }
        });
    });
}

// Проверка и применение фильтра бренда из sessionStorage
function checkBrandFilterFromStorage() {
    const selectedBrand = sessionStorage.getItem('selectedBrand');
    if (selectedBrand) {
        console.log('Found brand filter in storage:', selectedBrand);
        applyBrandFilter(selectedBrand);
        sessionStorage.removeItem('selectedBrand');
    }
}

// Применение фильтра по бренду
function applyBrandFilter(brandName) {
    console.log('Applying brand filter:', brandName);

    const brandCheckboxes = document.querySelectorAll('.brand-filter');
    let found = false;

    // Ищем чекбокс с нужным брендом
    brandCheckboxes.forEach(checkbox => {
        const checkboxBrandName = checkbox.getAttribute('data-brand-name');
        if (checkboxBrandName === brandName) {
            checkbox.checked = true;
            found = true;
            console.log('Brand filter applied:', brandName);
        }
    });

    if (found) {
        applyFilters();
        showBrandFilterNotification(brandName);
    } else {
        console.log('Brand not found in filters:', brandName);
    }
}

// Показать уведомление о применённом фильтре бренда
function showBrandFilterNotification(brandName) {
    // Удаляем старое уведомление если есть
    const oldNotification = document.getElementById('brandFilterNotification');
    if (oldNotification) oldNotification.remove();

    // Создаем новое уведомление
    const notification = document.createElement('div');
    notification.id = 'brandFilterNotification';
    notification.innerHTML = `
        <div style="background: #007bff; color: white; padding: 12px 16px; margin: 10px 0; border-radius: 6px; display: flex; justify-content: space-between; align-items: center;">
            <span>Показаны автомобили марки <strong>${brandName}</strong></span>
            <button onclick="clearBrandFilter()" style="background: none; border: none; color: white; cursor: pointer; font-size: 16px;">✕</button>
        </div>
    `;

    const container = document.querySelector('.cars-container');
    if (container) {
        container.parentNode.insertBefore(notification, container);
    }
}

// Очистка фильтра бренда
function clearBrandFilter() {
    document.querySelectorAll('.brand-filter').forEach(checkbox => {
        checkbox.checked = false;
    });

    const notification = document.getElementById('brandFilterNotification');
    if (notification) notification.remove();

    applyFilters();
}

// Основная функция применения фильтров
function applyFilters() {
    console.log('Applying filters...');

    // Получаем значения фильтров
    const filters = getFilterValues();

    console.log('Active filters:', filters);

    let visibleCount = 0;
    const cars = document.querySelectorAll('.car-card');

    // Применяем фильтры к каждой карточке
    cars.forEach(car => {
        const carData = getCarData(car);
        const isVisible = isCarVisible(carData, filters);

        car.style.display = isVisible ? 'block' : 'none';
        if (isVisible) visibleCount++;
    });

    // Обновляем счетчик и сортируем
    updateResultsCount(visibleCount);
    sortCars(filters.sortBy);

    console.log(`Filter result: ${visibleCount} cars visible`);

    // Показываем уведомление если есть видимые автомобили
    if (visibleCount > 0) {
        showFilterAppliedNotification();
    }
}

// Получение значений всех фильтров
function getFilterValues() {
    return {
        minPrice: parseInt(document.getElementById('minPrice')?.value) || 0,
        maxPrice: parseInt(document.getElementById('maxPrice')?.value) || 999999999,
        minYear: parseInt(document.getElementById('minYear')?.value) || 0,
        maxYear: parseInt(document.getElementById('maxYear')?.value) || 9999,
        maxMileage: parseInt(document.getElementById('maxMileage')?.value) || 9999999,
        selectedBrands: getSelectedValues('.brand-filter'),
        selectedBodyTypes: getSelectedValues('.body-type-filter'),
        selectedTransmissions: getSelectedValues('.transmission-filter'),
        sortBy: document.getElementById('sortSelect')?.value || 'newest'
    };
}

// Получение данных автомобиля из data-атрибутов
function getCarData(carElement) {
    return {
        price: parseInt(carElement.getAttribute('data-price')) || 0,
        year: parseInt(carElement.getAttribute('data-year')) || 0,
        mileage: parseInt(carElement.getAttribute('data-mileage')) || 0,
        brandId: carElement.getAttribute('data-brand-id') || '',
        brand: carElement.getAttribute('data-brand') || '',
        bodyType: carElement.getAttribute('data-body-type') || '',
        transmission: carElement.getAttribute('data-transmission') || ''
    };
}

// Проверка видимости автомобиля по фильтрам
function isCarVisible(carData, filters) {
    return (
        carData.price >= filters.minPrice &&
        carData.price <= filters.maxPrice &&
        carData.year >= filters.minYear &&
        carData.year <= filters.maxYear &&
        carData.mileage <= filters.maxMileage &&
        (filters.selectedBrands.length === 0 || filters.selectedBrands.includes(carData.brandId)) &&
        (filters.selectedBodyTypes.length === 0 || filters.selectedBodyTypes.includes(carData.bodyType)) &&
        (filters.selectedTransmissions.length === 0 || filters.selectedTransmissions.includes(carData.transmission))
    );
}

// Получение выбранных значений из чекбоксов
function getSelectedValues(selector) {
    const selected = [];
    document.querySelectorAll(selector + ':checked').forEach(checkbox => {
        selected.push(checkbox.value);
    });
    return selected;
}

// Сброс всех фильтров
function clearFilters() {
    console.log('Clearing all filters...');

    // Сбрасываем числовые поля
    document.querySelectorAll('input[type="number"]').forEach(input => {
        input.value = '';
    });

    // Сбрасываем чекбоксы
    document.querySelectorAll('input[type="checkbox"]').forEach(checkbox => {
        checkbox.checked = false;
    });

    // Сбрасываем сортировку
    const sortSelect = document.getElementById('sortSelect');
    if (sortSelect) sortSelect.value = 'newest';

    // Убираем уведомление о фильтре бренда
    const brandNotification = document.getElementById('brandFilterNotification');
    if (brandNotification) brandNotification.remove();

    // Показываем все карточки и обновляем счетчик
    const cars = document.querySelectorAll('.car-card');
    cars.forEach(car => {
        car.style.display = 'block';
    });

    updateResultsCount(cars.length);
    console.log('All filters cleared');
}

// Сортировка автомобилей
function sortCars(sortBy) {
    console.log('Sorting cars by:', sortBy);

    const container = document.getElementById('carsContainer');
    if (!container) return;

    // Получаем только видимые карточки
    const visibleCards = Array.from(container.querySelectorAll('.car-card[style*="display: block"]'));

    if (visibleCards.length === 0) return;

    // Сортируем карточки
    visibleCards.sort((a, b) => {
        const aPrice = parseInt(a.getAttribute('data-price')) || 0;
        const bPrice = parseInt(b.getAttribute('data-price')) || 0;
        const aYear = parseInt(a.getAttribute('data-year')) || 0;
        const bYear = parseInt(b.getAttribute('data-year')) || 0;

        switch(sortBy) {
            case 'cheap':
                return aPrice - bPrice;
            case 'expensive':
                return bPrice - aPrice;
            case 'year':
                return bYear - aYear;
            case 'newest':
            default:
                return 0; // Оставляем в исходном порядке
        }
    });

    // Переставляем карточки в DOM
    visibleCards.forEach(card => {
        container.appendChild(card);
    });

    console.log(`Sorted ${visibleCards.length} cars by ${sortBy}`);
}

// Обновление счетчика результатов
function updateResultsCount(count) {
    const resultsElement = document.querySelector('.results-count');
    if (resultsElement) {
        resultsElement.textContent = `Найдено ${count} автомобилей`;
    }
}

// Показать уведомление о применении фильтров
function showFilterAppliedNotification(message = 'Фильтры применены') {
    // Удаляем старое уведомление
    const oldNotification = document.querySelector('.filter-notification');
    if (oldNotification) oldNotification.remove();

    // Создаем новое уведомление
    const notification = document.createElement('div');
    notification.className = 'filter-notification';
    notification.textContent = message;
    notification.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: #28a745;
        color: white;
        padding: 12px 20px;
        border-radius: 6px;
        z-index: 10000;
        font-size: 14px;
        box-shadow: 0 4px 12px rgba(0,0,0,0.15);
    `;

    document.body.appendChild(notification);

    // Автоматически скрываем через 2 секунды
    setTimeout(() => {
        notification.remove();
    }, 2000);
}

// Функция для отладки - показать все данные автомобилей
function debugCarData() {
    const cars = document.querySelectorAll('.car-card');
    console.log('=== CAR DATA DEBUG ===');
    cars.forEach((car, index) => {
        const data = getCarData(car);
        console.log(`Car ${index + 1}:`, data);
    });
    console.log('=== END DEBUG ===');
}

// Экспортируем функции для глобального использования
window.navigateWithUrlFilterrr = navigateWithUrlFilterrr;
window.clearBrandFilter = clearBrandFilter;
window.debugCarData = debugCarData;




// Инициализация при загрузке страницы
document.addEventListener('DOMContentLoaded', function() {
    // Предотвращаем закрытие меню при наведении на него
    const menu = document.getElementById('userMenu');
    menu.addEventListener('mouseenter', () => clearTimeout(menuTimeout));
    menu.addEventListener('mouseleave', hideUserMenu);
});