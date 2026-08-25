const API_BASE = '/api/products';

// DOM elements
const productsBody = document.getElementById('productsBody');
const searchForm = document.getElementById('searchForm');
const createForm = document.getElementById('createForm');
const messageDiv = document.getElementById('message');
const errorSummary = document.getElementById('errorSummary');
const clearSearchBtn = document.getElementById('clearSearch');

// Load products on startup
document.addEventListener('DOMContentLoaded', () => {
    loadProducts();
});

// Event listeners
searchForm.addEventListener('submit', handleSearch);
createForm.addEventListener('submit', handleCreate);
clearSearchBtn.addEventListener('click', clearSearch);

// Functions
async function loadProducts() {
    try {
        const response = await fetch(API_BASE);
        if (!response.ok) throw new Error('Failed to load products');

        const products = await response.json();
        renderProducts(products);
        detectDataErrors(products);
    } catch (error) {
        showMessage('Error: ' + error.message, 'error');
    }
}

async function handleSearch(e) {
    e.preventDefault();

    const name = document.getElementById('searchName').value;
    const category = document.getElementById('searchCategory').value;

    let url = `${API_BASE}/search?`;
    if (name) url += `name=${encodeURIComponent(name)}&`;
    if (category) url += `category=${encodeURIComponent(category)}`;

    try {
        const response = await fetch(url);
        if (!response.ok) throw new Error('Search failed');

        const products = await response.json();
        renderProducts(products);
        detectDataErrors(products);
    } catch (error) {
        showMessage('Error: ' + error.message, 'error');
    }
}

function clearSearch() {
    document.getElementById('searchName').value = '';
    document.getElementById('searchCategory').value = '';
    loadProducts();
}

async function handleCreate(e) {
    e.preventDefault();

    const product = {
        name: document.getElementById('createName').value,
        price: parseFloat(document.getElementById('createPrice').value),
        category: document.getElementById('createCategory').value,
        isAvailable: true
    };

    try {
        const response = await fetch(API_BASE, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(product)
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.detail || 'Failed to create product');
        }

        showMessage('Product created successfully', 'success');
        createForm.reset();
        loadProducts();
    } catch (error) {
        showMessage('Error: ' + error.message, 'error');
    }
}

async function deleteProduct(id) {
    if (!confirm('Are you sure you want to delete this product?')) return;

    try {
        const response = await fetch(`${API_BASE}/${id}`, { method: 'DELETE' });
        if (!response.ok) throw new Error('Failed to delete product');

        showMessage('Product deleted successfully', 'success');
        loadProducts();
    } catch (error) {
        showMessage('Error: ' + error.message, 'error');
    }
}

function renderProducts(products) {
    productsBody.innerHTML = '';

    if (products.length === 0) {
        productsBody.innerHTML = '<tr><td colspan="7" style="text-align: center;">No products found</td></tr>';
        return;
    }

    products.forEach(product => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${product.id}</td>
            <td class="${!product.name ? 'empty-name' : ''}">${product.name || '(empty)'}</td>
            <td class="${getPriceClass(product.price)}">${formatPrice(product.price)}</td>
            <td>${product.category}</td>
            <td>${product.isAvailable ? 'Yes' : 'No'}</td>
            <td>${new Date(product.createdAt).toLocaleDateString()}</td>
            <td>
                <button onclick="deleteProduct(${product.id})" class="btn btn-danger">Delete</button>
            </td>
        `;
        productsBody.appendChild(row);
    });
}

function detectDataErrors(products) {
    const errors = [];

    products.forEach(product => {
        if (product.price < 0) {
            errors.push(`ID ${product.id}: "${product.name}" has a negative price ($${product.price})`);
        }
        if (product.price === 0) {
            errors.push(`ID ${product.id}: "${product.name}" has a zero price`);
        }
        if (product.price > 999999.99) {
            errors.push(`ID ${product.id}: "${product.name}" has an unrealistic price ($${product.price})`);
        }
        if (!product.name || product.name.trim() === '') {
            errors.push(`ID ${product.id}: Product with empty name`);
        }
    });

    if (errors.length > 0) {
        errorSummary.innerHTML = `
            <div class="error">
                <strong>Warning: Data errors detected:</strong>
                <ul style="margin-top: 10px; margin-left: 20px;">
                    ${errors.map(e => `<li>${e}</li>`).join('')}
                </ul>
                <p style="margin-top: 10px; font-style: italic;">
                    These data violate validation rules. The candidate must add validation to prevent them.
                </p>
            </div>
        `;
    } else {
        errorSummary.innerHTML = '';
    }
}

function getPriceClass(price) {
    if (price < 0) return 'price-negative';
    if (price === 0) return 'price-zero';
    if (price > 999999.99) return 'price-high';
    return '';
}

function formatPrice(price) {
    return '$' + price.toFixed(2);
}

function showMessage(text, type) {
    messageDiv.innerHTML = `<div class="${type}">${text}</div>`;
    setTimeout(() => { messageDiv.innerHTML = ''; }, 5000);
}
