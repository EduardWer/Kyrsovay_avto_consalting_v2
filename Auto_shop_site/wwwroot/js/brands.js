// brands.js - функционал для страницы марок

document.addEventListener('DOMContentLoaded', function() {
    // Элементы
    const brandSearch = document.getElementById('brandSearch');
    const filterBtns = document.querySelectorAll('.filter-btn');
    const brandsGrid = document.getElementById('brandsGrid');
    const loadMoreBtn = document.getElementById('loadMore');
    const brandCards = document.querySelectorAll('.brand-card');

    let currentFilters = {
        country: 'all',
        class: 'all'
    };

    // Поиск марок
    if (brandSearch) {
        brandSearch.addEventListener('input', function(e) {
            const searchTerm = e.target.value.toLowerCase();

            brandCards.forEach(card => {
                const brandName = card.querySelector('h3').textContent.toLowerCase();
                const isVisible = brandName.includes(searchTerm);

                card.style.display = isVisible ? 'block' : 'none';
                card.style.opacity = isVisible ? '1' : '0.3';
            });
        });
    }

    // Фильтрация по стране и классу
    filterBtns.forEach(btn => {
        btn.addEventListener('click', function() {
            const filterType = this.parentElement.classList.contains('filter-buttons') ?
                this.closest('.filter-group').querySelector('label').textContent.toLowerCase() : '';

            // Определяем тип фильтра
            if (filterType.includes('страна')) {
                currentFilters.country = this.dataset.country;
                updateActiveFilter(this, 'country');
            } else if (filterType.includes('класс')) {
                currentFilters.class = this.dataset.class;
                updateActiveFilter(this, 'class');
            }

            applyFilters();
        });
    });

    function updateActiveFilter(activeBtn, filterType) {
        // Убираем активный класс у всех кнопок этой группы
        const parent = activeBtn.closest('.filter-buttons');
        parent.querySelectorAll('.filter-btn').forEach(btn => {
            btn.classList.remove('active');
        });

        // Добавляем активный класс нажатой кнопке
        activeBtn.classList.add('active');
    }

    function applyFilters() {
        brandCards.forEach(card => {
            const country = card.dataset.country;
            const carClass = card.dataset.class;

            const countryMatch = currentFilters.country === 'all' || country === currentFilters.country;
            const classMatch = currentFilters.class === 'all' || carClass === currentFilters.class;

            if (countryMatch && classMatch) {
                card.style.display = 'block';
                setTimeout(() => {
                    card.style.opacity = '1';
                    card.style.transform = 'translateY(0)';
                }, 50);
            } else {
                card.style.opacity = '0.3';
                card.style.transform = 'translateY(10px)';
                setTimeout(() => {
                    card.style.display = 'none';
                }, 300);
            }
        });
    }

    // Кнопка "Показать еще"
    if (loadMoreBtn) {
        loadMoreBtn.addEventListener('click', function() {
            // Здесь можно добавить загрузку дополнительных марок
            alert('Функция "Показать еще" в разработке');
        });
    }

    // Анимация появления карточек
    function animateCards() {
        brandCards.forEach((card, index) => {
            setTimeout(() => {
                card.style.opacity = '1';
                card.style.transform = 'translateY(0)';
            }, index * 100);
        });
    }

    // Инициализация анимации
    setTimeout(animateCards, 500);
});

