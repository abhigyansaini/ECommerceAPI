/**
 * ECommerce Frontend App Logic
 */

// Configuration — relative URL since frontend is served from the same API origin
const API_BASE_URL = '/api';
let authState = {
    token: localStorage.getItem('jwt_token') || null,
    user: null, // Would decode from JWT ideally
};

let cartState = JSON.parse(localStorage.getItem('cart') || '[]');

// DOM Elements
const elements = {
    loginBtn: document.getElementById('loginBtn'),
    authModal: document.getElementById('authModal'),
    closeAuthBtn: document.getElementById('closeAuthBtn'),
    authForm: document.getElementById('authForm'),
    toggleAuthMode: document.getElementById('toggleAuthMode'),
    authTitle: document.getElementById('authTitle'),
    authSubmitBtn: document.getElementById('authSubmitBtn'),
    authError: document.getElementById('authError'),

    cartModal: document.getElementById('cartModal'),
    openCartBtn: document.getElementById('openCartBtn'),
    closeCartBtn: document.getElementById('closeCartBtn'),
    cartBadge: document.getElementById('cartBadge'),
    cartItemsContainer: document.getElementById('cartItems'),
    cartTotalValue: document.getElementById('cartTotalValue'),
    checkoutBtn: document.getElementById('checkoutBtn'),

    productGrid: document.getElementById('productGrid'),
    categoryFilter: document.getElementById('categoryFilter'),
    toastContainer: document.getElementById('toastContainer')
};

// Global State
let isLoginMode = true;
let products = [];
let categories = [];

// ==========================================
// Initialization
// ==========================================
document.addEventListener('DOMContentLoaded', () => {
    initAuthUI();
    updateCartUI();
    fetchCategories();
    fetchProducts();
    setupEventListeners();
});

function setupEventListeners() {
    // Auth Modal
    elements.loginBtn.addEventListener('click', () => {
        if (authState.token) {
            logout();
        } else {
            elements.authModal.classList.add('active');
        }
    });

    elements.closeAuthBtn.addEventListener('click', () => {
        elements.authModal.classList.remove('active');
        elements.authError.classList.add('hidden');
    });

    elements.toggleAuthMode.addEventListener('click', (e) => {
        e.preventDefault();
        isLoginMode = !isLoginMode;
        elements.authTitle.textContent = isLoginMode ? 'Welcome Back' : 'Create Account';
        elements.authSubmitBtn.textContent = isLoginMode ? 'Login' : 'Sign Up';
        elements.toggleAuthMode.textContent = isLoginMode ? 'Sign Up' : 'Login';
        elements.authError.classList.add('hidden');
    });

    elements.authForm.addEventListener('submit', handleAuthSubmit);

    // Cart Modal
    elements.openCartBtn.addEventListener('click', () => {
        elements.cartModal.classList.add('active');
    });

    elements.closeCartBtn.addEventListener('click', () => {
        elements.cartModal.classList.remove('active');
    });

    // Close modals on outside click
    window.addEventListener('click', (e) => {
        if (e.target === elements.authModal) elements.authModal.classList.remove('active');
        if (e.target === elements.cartModal) elements.cartModal.classList.remove('active');
    });

    // Filter
    elements.categoryFilter.addEventListener('change', (e) => {
        const catId = e.target.value;
        if (catId) {
            fetchProducts(1, 10, catId);
        } else {
            fetchProducts();
        }
    });

    // Checkout
    elements.checkoutBtn.addEventListener('click', handleCheckout);
}

// ==========================================
// API Handling
// ==========================================

async function fetchCategories() {
    try {
        const res = await fetch(`${API_BASE_URL}/Categories`);
        if (res.ok) {
            categories = await res.json();
            categories.forEach(cat => {
                const opt = document.createElement('option');
                opt.value = cat.id;
                opt.textContent = cat.name;
                elements.categoryFilter.appendChild(opt);
            });
        }
    } catch (err) {
        console.error('Error fetching categories:', err);
    }
}

async function fetchProducts(pageNumber = 1, pageSize = 20, categoryId = '') {
    try {
        elements.productGrid.innerHTML = '<div class="loader">Loading products...</div>';
        const query = new URLSearchParams({ pageNumber, pageSize });
        if (categoryId) query.append('categoryId', categoryId);

        const res = await fetch(`${API_BASE_URL}/Products?${query.toString()}`);
        if (res.ok) {
            const data = await res.json();
            // API returns a PagedList: { items: [...], currentPage, totalPages, ... }
            products = data.items || [];
            renderProducts(products);
        } else {
            showToast('Failed to load products', 'error');
            elements.productGrid.innerHTML = '<p>Failed to load products. Ensure API is running.</p>';
        }
    } catch (err) {
        console.error('API Error:', err);
        elements.productGrid.innerHTML = `<p>Cannot connect to the server.</p>`;
    }
}

// ==========================================
// UI Rendering
// ==========================================

function renderProducts(productArray) {
    if (!productArray || productArray.length === 0) {
        elements.productGrid.innerHTML = '<p>No products found.</p>';
        return;
    }

    elements.productGrid.innerHTML = '';

    // Abstract icons mapping pseudo logic
    const icons = ['💻', '📱', '🎧', '⌚', '📺', '🚀'];

    productArray.forEach((prod, index) => {
        const icon = icons[index % icons.length];

        const card = document.createElement('div');
        card.className = 'product-card';
        card.innerHTML = `
            <div class="product-image-placeholder">${icon}</div>
            <div class="product-cat">${prod.categoryName || 'Tech'}</div>
            <h3 class="product-title" title="${prod.name}">${prod.name}</h3>
            <p class="product-stock ${prod.stock < 5 ? 'low' : ''}">Stock: ${prod.stock}</p>
            <div class="product-price">$${prod.price.toFixed(2)}</div>
            <div class="product-actions">
                <button class="btn btn-primary full-width" onclick="addToCart(${prod.id})" ${prod.stock === 0 ? 'disabled' : ''}>
                    ${prod.stock === 0 ? 'Out of Stock' : 'Add to Cart'}
                </button>
            </div>
        `;
        elements.productGrid.appendChild(card);
    });
}

// ==========================================
// Authentication
// ==========================================

function initAuthUI() {
    if (authState.token) {
        elements.loginBtn.textContent = 'Logout';
        elements.loginBtn.classList.replace('btn-outline', 'btn-secondary');
    } else {
        elements.loginBtn.textContent = 'Login';
        elements.loginBtn.classList.replace('btn-secondary', 'btn-outline');
    }
}

async function handleAuthSubmit(e) {
    e.preventDefault();
    const email = document.getElementById('authEmail').value;
    const password = document.getElementById('authPassword').value;

    // For registration, we assume name = email prefix for simplicity
    const name = email.split('@')[0];

    const endpoint = isLoginMode ? '/Auth/login' : '/Auth/register';
    const payload = isLoginMode ? { email, password } : { name, email, password };

    try {
        elements.authSubmitBtn.disabled = true;
        elements.authSubmitBtn.textContent = 'Processing...';

        const res = await fetch(`${API_BASE_URL}${endpoint}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (res.ok) {
            if (isLoginMode) {
                const data = await res.json();
                authState.token = data.token;
                localStorage.setItem('jwt_token', data.token);
                initAuthUI();
                elements.authModal.classList.remove('active');
                showToast('Welcome back!', 'success');
            } else {
                showToast('Registration successful! Please login.', 'success');
                // Switch back to login mode automatically
                elements.toggleAuthMode.click();
            }
        } else {
            const errBody = await res.text();
            elements.authError.textContent = 'Auth Failed: ' + (errBody || 'Invalid credentials');
            elements.authError.classList.remove('hidden');
        }
    } catch (err) {
        elements.authError.textContent = 'Connection Error';
        elements.authError.classList.remove('hidden');
    } finally {
        elements.authSubmitBtn.disabled = false;
        elements.authSubmitBtn.textContent = isLoginMode ? 'Login' : 'Sign Up';
    }
}

function logout() {
    authState.token = null;
    localStorage.removeItem('jwt_token');
    initAuthUI();
    showToast('Logged out successfully', 'success');
}

// ==========================================
// Shopping Cart Logic
// ==========================================

function addToCart(productId) {
    const product = products.find(p => p.id === productId);
    if (!product) return;

    const existing = cartState.find(item => item.productId === productId);

    if (existing) {
        if (existing.quantity < product.stock) {
            existing.quantity += 1;
            showToast('Cart updated', 'success');
        } else {
            showToast('Not enough stock available', 'error');
            return;
        }
    } else {
        cartState.push({
            productId: product.id,
            name: product.name,
            price: product.price,
            quantity: 1,
            maxStock: product.stock
        });
        showToast('Added to cart', 'success');
    }

    saveCart();
}

function updateQuantity(productId, delta) {
    const item = cartState.find(i => i.productId === productId);
    if (!item) return;

    const newQty = item.quantity + delta;
    if (newQty > 0 && newQty <= item.maxStock) {
        item.quantity = newQty;
    } else if (newQty === 0) {
        cartState = cartState.filter(i => i.productId !== productId);
    }
    saveCart();
}

function removeItem(productId) {
    cartState = cartState.filter(i => i.productId !== productId);
    saveCart();
}

function saveCart() {
    localStorage.setItem('cart', JSON.stringify(cartState));
    updateCartUI();
}

function updateCartUI() {
    // Update Badge
    const totalItems = cartState.reduce((sum, item) => sum + item.quantity, 0);
    elements.cartBadge.textContent = totalItems;

    if (totalItems > 0) {
        elements.cartBadge.style.display = 'flex';
        elements.checkoutBtn.disabled = false;
    } else {
        elements.cartBadge.style.display = 'none';
        elements.checkoutBtn.disabled = true;
    }

    // Update List
    if (cartState.length === 0) {
        elements.cartItemsContainer.innerHTML = '<p class="empty-state">Your cart is empty.</p>';
        elements.cartTotalValue.textContent = '$0.00';
        return;
    }

    elements.cartItemsContainer.innerHTML = '';
    let total = 0;

    cartState.forEach(item => {
        total += (item.price * item.quantity);
        const div = document.createElement('div');
        div.className = 'cart-item';
        div.innerHTML = `
            <div class="cart-item-img">📦</div>
            <div class="cart-item-info">
                <div class="cart-item-title">${item.name}</div>
                <div class="cart-item-price">$${item.price.toFixed(2)}</div>
                <div class="cart-item-actions">
                    <button class="qty-btn" onclick="updateQuantity(${item.productId}, -1)">-</button>
                    <span>${item.quantity}</span>
                    <button class="qty-btn" onclick="updateQuantity(${item.productId}, 1)" ${item.quantity >= item.maxStock ? 'disabled' : ''}>+</button>
                    <button class="remove-item" onclick="removeItem(${item.productId})">Remove</button>
                </div>
            </div>
        `;
        elements.cartItemsContainer.appendChild(div);
    });

    elements.cartTotalValue.textContent = `$${total.toFixed(2)}`;
}

// ==========================================
// Checkout
// ==========================================
async function handleCheckout() {
    if (!authState.token) {
        elements.cartModal.classList.remove('active');
        elements.authModal.classList.add('active');
        showToast('Please login to checkout', 'error');
        return;
    }

    if (cartState.length === 0) return;

    try {
        elements.checkoutBtn.disabled = true;
        elements.checkoutBtn.textContent = 'Processing...';

        const orderItems = cartState.map(item => ({
            productId: item.productId,
            quantity: item.quantity
        }));

        const res = await fetch(`${API_BASE_URL}/Orders`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authState.token}`
            },
            body: JSON.stringify({ orderItems })
        });

        if (res.ok) {
            cartState = [];
            saveCart();
            elements.cartModal.classList.remove('active');
            showToast('Order placed successfully!', 'success');
            // Refresh products to show updated stock
            fetchProducts();
        } else {
            const err = await res.text();
            showToast('Checkout failed: ' + err, 'error');
        }
    } catch (err) {
        showToast('Connection error during checkout', 'error');
    } finally {
        elements.checkoutBtn.textContent = 'Proceed to Checkout';
        if (cartState.length > 0) elements.checkoutBtn.disabled = false;
    }
}

// ==========================================
// Utilities
// ==========================================
function showToast(message, type = 'success') {
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;

    // Icon
    const icon = type === 'success' ? '✓' : '✗';

    toast.innerHTML = `
        <div style="font-weight:bold; font-size:1.2rem;">${icon}</div>
        <div>${message}</div>
    `;

    elements.toastContainer.appendChild(toast);

    // Auto remove
    setTimeout(() => {
        toast.classList.add('fade-out');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}
