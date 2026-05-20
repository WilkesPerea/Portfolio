const menuLucnch = document.getElementById('itemsMenuLunch');
const menuDinner = document.getElementById('itemsMenuAvondeten');
const menuDessert = document.getElementById('itemsMenuDessert');
const menuSnack = document.getElementById('itemsMenuSnack');
const menuBijgerecht = document.getElementById('itemsMenuBijgerecht');
const menuDelicatesse = document.getElementById('itemsMenuDelicatesse');
const menuDrinken = document.getElementById('itemsMenuDrinken');

const menuContainer = document.getElementById('menuContainer');

const newsImage = document.getElementById('newsImage');

if (newsImage) {
    let bannerIndex = 1;

    // Add Tailwind transition classes for opacity and ease
    newsImage.classList.add('transition-opacity', 'duration-700', 'ease-in-out');

    setInterval(() => {
        newsImage.classList.remove('opacity-100');
        newsImage.classList.add('opacity-0'); // Fade out

        setTimeout(() => {
            bannerIndex = (bannerIndex % 2) + 1; // Cycle between 1 and 2
            newsImage.src = `storage/extra_update_images/banner${bannerIndex}.png`;

            // Wait for image to load before fading in
            newsImage.onload = () => {
                newsImage.classList.remove('opacity-0');
                newsImage.classList.add('opacity-100'); // Fade in
            };
        }, 700); // Match the duration with Tailwind's duration-700
    }, 5000);
    // Ensure initial state is visible
    newsImage.classList.add('opacity-100');
}




async function loadMenu() {
    // Check if menu data exists in localStorage
    const localMenu = localStorage.getItem('menu');
    if (localMenu) {
        try {
            const menuData = JSON.parse(localMenu);
            DisplayMenu(menuData);
            // Optionally, refresh in background
            fetchAndUpdateMenu();
        } catch (e) {
            // If parsing fails, fallback to fetch
            await fetchAndUpdateMenu();
        }
    } else {
        await fetchAndUpdateMenu();
    }
}

async function fetchAndUpdateMenu() {
    try {
        const response = await fetch('/storage/json/itemsMenu.json');
        const fetchData = await response.json();
        localStorage.setItem('menu', JSON.stringify(fetchData));
        DisplayMenu(fetchData);
    } catch (error) {
        console.error('Error fetching menu data:', error);
    }
}

loadMenu();

const searchForm = document.getElementById("searchForm");

searchForm.addEventListener("submit", (event) => {
    event.preventDefault();
    const searchInput = document.getElementById("searchInput").value.toLowerCase();
    const category = document.getElementById("category").value;
    const menuData = JSON.parse(localStorage.getItem("menu"));
    if (!menuData || !menuData.menu) {
        alert("No menu data found.");
        return;
    }

    // Prepare filtered menu structure
    const filteredMenu = {
        menu: {}
    };
    let hasResults = false;

    // Map select value to menu keys
    const categoryMap = {
        lunch: "lunch",
        dinner: "avondeten",
        dessert: "dessert",
        snack: "snack",
        drinks: "drinken",
        delicacy: "delicatesse",
        bijgerecht: "bijgerecht"
    };

    // If a category is selected, filter only that category
    if (category && categoryMap[category]) {
        const key = categoryMap[category];
        const items = menuData.menu[key] || [];
        const filteredItems = items.filter(item =>
            item.name.toLowerCase().includes(searchInput)
        );
        filteredMenu.menu[key] = filteredItems;
        hasResults = filteredItems.length > 0;
    } else {
        // No category selected, search all categories
        Object.keys(menuData.menu).forEach(key => {
            const items = menuData.menu[key];
            const filteredItems = items.filter(item =>
                item.name.toLowerCase().includes(searchInput)
            );
            filteredMenu.menu[key] = filteredItems;
            if (filteredItems.length > 0) hasResults = true;
        });
    }

    // Call DisplayMenu with the filtered results
    DisplayMenu(filteredMenu);
});


// Optimized DisplayMenu to avoid repetition
async function DisplayMenu(data) {
    // Map menu keys to their corresponding DOM elements and section titles
    const menuMap = {
        lunch: { element: menuLucnch, title: "Lunch Menu" },
        avondeten: { element: menuDinner, title: "Dinner Menu" },
        dessert: { element: menuDessert, title: "Dessert Menu" },
        snack: { element: menuSnack, title: "Snack Menu" },
        bijgerecht: { element: menuBijgerecht, title: "Side Dish Menu" },
        delicatesse: { element: menuDelicatesse, title: "Delicacy Menu" },
        drinken: { element: menuDrinken, title: "Drinks Menu" }
    };

    // Clear the menu container
    menuContainer.innerHTML = "";

    let hasAnyItems = false;

    // Card template generator
    function createCard(element) {
        const formattedIngredients = Array.isArray(element.ingredients)
            ? element.ingredients.map(i => i.charAt(0).toUpperCase() + i.slice(1)).join(' - ')
            : element.ingredients;

        return `
            <div class="border-2 border-beige rounded-lg p-4 mb-4 bg-lightGrey flex justify-between items-center h-55">
                <div class="flex flex-col justify-between items-left">
                    <h3 class="text-xl font-bold mb-2">${element.name}</h3>
                    <p class="text-gray-700 mb-2 w-50">${formattedIngredients}</p>
                    <p class="text-cetaceanBlue font-semibold">Price: €${element.priceGeo}</p>
                    <p class="text-cetaceanBlue font-semibold">Spice Level: ${element.spiceLevel}</p>
                    <p class="text-cetaceanBlue font-semibold">Halal: ${element.halal}</p>
                </div>
                <div class="flex items-center justify-center w-32 h-32 overflow-hidden">
                    <img src="${element.image.src}" alt="${element.image.alt}" class="object-contain object-center w-full h-full" />
                </div>
            </div>
        `;
    }

    // Render each menu category only if it has items
    Object.entries(menuMap).forEach(([key, { title }]) => {
        const items = data.menu[key] || [];
        if (items.length > 0) {
            hasAnyItems = true;
            // Create and append the title
            const h2 = document.createElement("h2");
            h2.className = "text-3xl font-bold font-heading mt-2 mb-4 text-center";
            h2.textContent = title;
            menuContainer.appendChild(h2);

            // Create and append the grid container
            const grid = document.createElement("div");
            grid.className = "grid gap-2 xl:grid-cols-3 lg:grid-cols-3 md:grid-cols-12 sm:grid-cols-12";
            items.forEach(item => {
                const userDiv = document.createElement("div");
                userDiv.innerHTML = createCard(item);
                grid.appendChild(userDiv);
            });
            menuContainer.appendChild(grid);
        }
    });

    // If no items in any category, show one "No results found"
    if (!hasAnyItems) {
        const noResults = document.createElement("h2");
        noResults.className = "text-2xl font-bold font-heading mt-4 mb-10 text-center";
        noResults.textContent = "No results found";
        menuContainer.appendChild(noResults);
    }
}
