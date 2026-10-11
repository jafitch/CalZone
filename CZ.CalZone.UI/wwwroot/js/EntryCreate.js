document.addEventListener('DOMContentLoaded', async function () {
    const searchInput = document.getElementById('foodSearch');
    const foodSelect = document.getElementById('FoodId');
    let originalOptions = Array.from(foodSelect.options).map(option => ({
        value: option.value,
        text: option.text
    }));

    // Load search term from query string if it exists
    const urlParams = new URLSearchParams(window.location.search);
    const searchParam = urlParams.get('search');
    if (searchParam) {
        searchInput.value = searchParam;
        // Trigger the input event to filter options
        searchInput.dispatchEvent(new Event('input'));
    }

    searchInput.addEventListener('input', async function () {
        const searchTerm = this.value.toLowerCase();
        await filterFoodOptions(searchTerm, foodSelect, originalOptions);
    });

    // Add blur event listener to fetch from SearchFDC
    searchInput.addEventListener('blur', async function () {
        if (foodSelect.options.length !== 0 && foodSelect.options[0].enabled) {
            // If there are already options, do not fetch from SearchFDC
            return;
        }
        const searchTerm = this.value.trim();
        if (searchTerm.length === 0) {
            return;
        }

        try {
            // Call the SearchFDC action
            const response = await fetch(`/Entry/SearchFDC?query=${encodeURIComponent(searchTerm)}`);
            const foodsList = await response.json();

            // Clear the select
            foodSelect.innerHTML = '';

            // Add the returned food items to the dropdown
            if (foodsList && foodsList.length > 0) {
                foodsList.forEach(food => {
                    const option = document.createElement('option');
                    option.value = food.fdcId;
                    if (food.brandName != null)
                        option.text = `${food.description} - ${food.brandName}`;
                    else
                        option.text = `${food.description} - ${food.brandOwner}`;
                    foodSelect.appendChild(option);
                });
            } else {
                const noResultsOption = document.createElement('option');
                noResultsOption.text = 'No results found from USDA FDC';
                noResultsOption.disabled = true;
                foodSelect.appendChild(noResultsOption);
            }
        } catch (error) {
            console.error('Error fetching food data:', error);
            const errorOption = document.createElement('option');
            errorOption.text = 'Error fetching data';
            errorOption.disabled = true;
            foodSelect.innerHTML = '';
            foodSelect.appendChild(errorOption);
        }
    });

    // Add event listener to the dropdown to add FDC items to the Foods database
    foodSelect.addEventListener('change', async function () {
        const selectedOption = this.options[this.selectedIndex];
        if (selectedOption && selectedOption.value) {
            // Check if the selected item is already in originalOptions
            if (originalOptions.some(option => option.value === selectedOption.value)) {
                return;
            }
            
            // Save the search term for use on successful addition
            const searchTerm = searchInput.value.trim();
            const fdcId = selectedOption.value;
            try {
                //Log attempted fdcId to console
                console.log(fdcId);
                const response = await fetch(`/Entry/AddFoodFromFDC?fdcId=${encodeURIComponent(fdcId)}`, {
                    method: 'POST'
                })
                    // Log the response to the console
                    .then((res) => {
                        if (res.ok) {
                            console.log(`Food with FDC ID ${fdcId} added to the database.`);
                        } else {
                            console.error(`Failed to add food with FDC ID ${fdcId}.`);
                        }
                        return res.text();
                    }).then(async (text) => {
                        if (text === "00000000-0000-0000-0000-000000000000") {
                            console.error(`Failed to add food with FDC ID ${fdcId}.`);
                        }
                        else {
                            // On success, log the new food ID returned from the server, clear and repopulate the dropdown with the new food item, and select it
                            console.log(`Food with FDC ID ${fdcId} added to the database with ID: ${text}`);
                            await reloadFoodOptions();
                            // Update originalOptions only after adding to database
                            originalOptions = Array.from(foodSelect.options).map(option => ({
                                value: option.value,
                                text: option.text
                            }));
                            await filterFoodOptions(searchTerm, foodSelect, originalOptions);

                            // Select the newly added food item in the dropdown
                            const newOption = Array.from(foodSelect.options).find(option => option.value === text);
                            if (newOption) {
                                newOption.selected = true;
                            }
                        }
                    });
            } catch (error) {
                console.error('Error adding food to database:', error);
            }
        }
    });
});

async function reloadFoodOptions() {
    const foodSelect = document.getElementById('FoodId');
    
    try {
        // Call the Food controller to get the list of foods
        const response = await fetch(`/Food/GetFoods`);
        const foodsList = await response.json();

        // Clear the select
        foodSelect.innerHTML = '';

        // Add the returned food items to the dropdown
        if (foodsList && foodsList.length > 0) {
            foodsList.forEach(food => {
                const option = document.createElement('option');
                option.value = food.id;
                option.text = food.productBrand 
                    ? `${food.description} - ${food.productBrand}` 
                    : food.description;
                foodSelect.appendChild(option);
                console.log(`Added food option: ${option.text} with ID: ${option.value} to the dropdown.`);
            });
            console.log(foodsList.length + ' food options loaded into the dropdown.');
        } else {
            const noResultsOption = document.createElement('option');
            noResultsOption.text = 'No foods found';
            noResultsOption.disabled = true;
            foodSelect.appendChild(noResultsOption);
        }
    } catch (error) {
        console.error('Error fetching food data:', error);
        const errorOption = document.createElement('option');
        errorOption.text = 'Error fetching data';
        errorOption.disabled = true;
        foodSelect.innerHTML = '';
        foodSelect.appendChild(errorOption);
    }
}

async function filterFoodOptions(searchTerm, foodSelect, originalOptions) {
    // Update the query string with the search value
    const newUrl = new URL(window.location);
    if (searchTerm) {
        newUrl.searchParams.set('search', searchTerm);
    } else {
        newUrl.searchParams.delete('search');
    }
    window.history.pushState({}, '', newUrl);

    // Clear current options
    foodSelect.innerHTML = '';

    // Filter and add matching options
    originalOptions.forEach(option => {
        if (option.text.toLowerCase().includes(searchTerm.toLowerCase())) {
            const newOption = document.createElement('option');
            newOption.value = option.value;
            newOption.text = option.text;
            foodSelect.appendChild(newOption);
        }
    });

    // If no results, show empty select
    if (foodSelect.options.length === 0) {
        const emptyOption = document.createElement('option');
        emptyOption.text = 'No results found';
        emptyOption.disabled = true;
        foodSelect.appendChild(emptyOption);
    }
}