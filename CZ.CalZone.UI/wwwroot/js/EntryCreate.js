/**
 * EntryCreate.js
 *
 * Provides the client-side logic for the entry creation form's food selection workflow.
 * The script supports:
 * - filtering the available foods as the user types
 * - searching USDA FDC when the user blurs the search field
 * - importing an FDC result into the local Foods table
 * - reloading the select list and preserving the chosen value after save
 *
 * This behavior is driven by the `foodSearch` input and the `FoodId` select element.
 */

document.addEventListener('DOMContentLoaded', async function () {
    // We need a reference to the quick-search input and the underlying dropdown
    // so the user can type a partial name and receive instant filtering.
    const searchInput = document.getElementById('foodSearch');
    const foodSelect = document.getElementById('FoodId');

    // Capture the server-rendered options so they can be filtered client-side
    // without re-fetching from the server on every keystroke.
    let originalOptions = Array.from(foodSelect.options).map(option => ({
        value: option.value,
        text: option.text
    }));

    // If the page was opened with a `search` query string, restore that value
    // and apply the filter immediately to keep the UI state consistent with the URL.
    const urlParams = new URLSearchParams(window.location.search);
    const searchParam = urlParams.get('search');
    if (searchParam) {
        searchInput.value = searchParam;
        // Trigger the input event to filter options
        searchInput.dispatchEvent(new Event('input'));
    }

    // As the user types, narrow the dropdown to matches in the existing food list.
    searchInput.addEventListener('input', async function () {
        const searchTerm = this.value.toLowerCase();
        await filterFoodOptions(searchTerm, foodSelect, originalOptions);
    });

    // If the search field loses focus and no local results are present, fetch
    // suggested foods from the USDA FDC API using the current query.
    searchInput.addEventListener('blur', async function () {
        // If the dropdown already has options, avoid queries that would overwrite a valid
        // local list while the user is still narrowing their selection.
        if (foodSelect.options.length !== 0 || foodSelect.options[0].text !== 'No results found') {
            // If there are already options, do not fetch from SearchFDC
            console.log('Local options exist, skipping USDA FDC search.');
            return;
        }
        const searchTerm = this.value.trim();
        if (searchTerm.length === 0) {
            return;
        }

        try {
            // Call the SearchFDC action. The response is an array of USDA food matches.
            const response = await fetch(`/Entry/SearchFDC?query=${encodeURIComponent(searchTerm)}`);
            const foodsList = await response.json();

            // Clear the select before repopulating it with FDC search results.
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
                // Present a clear empty state when USDA returns no matches.
                const noResultsOption = document.createElement('option');
                noResultsOption.text = 'No results found from USDA FDC';
                noResultsOption.disabled = true;
                foodSelect.appendChild(noResultsOption);
            }
        } catch (error) {
            // Surface the failure to the console and show the user a friendly message.
            console.error('Error fetching food data:', error);
            const errorOption = document.createElement('option');
            errorOption.text = 'Error fetching data';
            errorOption.disabled = true;
            foodSelect.innerHTML = '';
            foodSelect.appendChild(errorOption);
        }
    });

    // When the user selects an FDC result, save it to the local Foods table so it can be
    // used in the database like any other food item.
    foodSelect.addEventListener('change', async function () {
        const selectedOption = this.options[this.selectedIndex];
        if (selectedOption && selectedOption.value) {
            // Do not re-import an item that is already part of the server-rendered set.
            if (originalOptions.some(option => option.value === selectedOption.value)) {
                return;
            }

            // Preserve the current search filter so we can reapply it after saving.
            const searchTerm = searchInput.value.trim();
            const fdcId = selectedOption.value;
            try {
                // Log attempted FDC ID to console for debugging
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
                            // On success, reload the list from the database, restore the
                            // current filter, and select the newly created item.
                            console.log(`Food with FDC ID ${fdcId} added to the database with ID: ${text}`);
                            await reloadFoodOptions();

                            // Update the originalOptions cache to include the newly-saved item
                            // so future filtering logic does not treat it as an external import.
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

/**
 * Fetches the current list of Food records from the server and repopulates the
 * `FoodId` dropdown with the latest set of options.
 *
 * This function is used after a food is added from FDC so the user immediately
 * sees the newly created database record in the select list.
 */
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

/**
 * Filters the select list using the current search term while updating the URL
 * query string so the user's search state is reflected in the browser history.
 *
 * @param {string} searchTerm The text entered by the user.
 * @param {HTMLSelectElement} foodSelect The dropdown being filtered.
 * @param {Array<{ value: string, text: string }>} originalOptions The full set of options before filtering.
 */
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