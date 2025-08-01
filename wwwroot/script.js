// Global variables
let currentUser = null;
let isAuthenticated = false;

// API Base URL
const API_BASE = '/api';

// Initialize the application
document.addEventListener('DOMContentLoaded', function() {
    checkAuthentication();
    loadInitialData();
    setupEventListeners();
});

// Authentication Functions
async function checkAuthentication() {
    try {
        const response = await fetch(`${API_BASE}/auth/user-info`, {
            credentials: 'include'
        });
        
        if (response.ok) {
            const userData = await response.json();
            currentUser = userData;
            isAuthenticated = true;
            updateAuthUI();
            showAddButtons();
        } else {
            updateAuthUI();
        }
    } catch (error) {
        console.error('Authentication check failed:', error);
        updateAuthUI();
    }
}

function updateAuthUI() {
    const authButtons = document.getElementById('authButtons');
    const userInfo = document.getElementById('userInfo');
    const username = document.getElementById('username');

    if (isAuthenticated && currentUser) {
        authButtons.style.display = 'none';
        userInfo.style.display = 'flex';
        username.textContent = `Welcome, ${currentUser.username}!`;
    } else {
        authButtons.style.display = 'flex';
        userInfo.style.display = 'none';
    }
}

function showAddButtons() {
    if (isAuthenticated) {
        document.getElementById('addGearBtn').style.display = 'inline-flex';
        document.getElementById('addBookBtn').style.display = 'inline-flex';
    }
}

// Modal Functions
function showLoginForm() {
    document.getElementById('loginModal').style.display = 'block';
}

function showRegisterForm() {
    document.getElementById('registerModal').style.display = 'block';
}

function showAddGearForm() {
    document.getElementById('addGearModal').style.display = 'block';
}

function showAddBookForm() {
    document.getElementById('addBookModal').style.display = 'block';
}

function closeModal(modalId) {
    document.getElementById(modalId).style.display = 'none';
}

// Tab Functions
function showTab(tabName) {
    // Hide all tab contents
    const tabContents = document.querySelectorAll('.tab-content');
    tabContents.forEach(content => content.classList.remove('active'));
    
    // Remove active class from all tab buttons
    const tabButtons = document.querySelectorAll('.tab-btn');
    tabButtons.forEach(btn => btn.classList.remove('active'));
    
    // Show selected tab content
    document.getElementById(tabName).classList.add('active');
    
    // Add active class to clicked button
    event.target.classList.add('active');
    
    // Load data for the selected tab
    if (tabName === 'sports-gear') {
        loadSportsGear();
    } else if (tabName === 'books') {
        loadBooks();
    } else if (tabName === 'relationships') {
        loadRelationships();
    }
}

// Event Listeners
function setupEventListeners() {
    // Login form
    document.getElementById('loginForm').addEventListener('submit', handleLogin);
    
    // Register form
    document.getElementById('registerForm').addEventListener('submit', handleRegister);
    
    // Add gear form
    document.getElementById('addGearForm').addEventListener('submit', handleAddGear);
    
    // Add book form
    document.getElementById('addBookForm').addEventListener('submit', handleAddBook);
    
    // Link book form
    document.getElementById('linkBookForm').addEventListener('submit', handleLinkBook);
    
    // Close modals when clicking outside
    window.onclick = function(event) {
        const modals = document.querySelectorAll('.modal');
        modals.forEach(modal => {
            if (event.target === modal) {
                modal.style.display = 'none';
            }
        });
    };
}

// Authentication Handlers
async function handleLogin(event) {
    event.preventDefault();
    
    const username = document.getElementById('loginUsername').value;
    const password = document.getElementById('loginPassword').value;
    
    try {
        const response = await fetch(`${API_BASE}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            credentials: 'include',
            body: JSON.stringify({ username, password })
        });
        
        if (response.ok) {
            const data = await response.json();
            currentUser = data;
            isAuthenticated = true;
            updateAuthUI();
            showAddButtons();
            closeModal('loginModal');
            showSuccess('Login successful!');
            loadInitialData();
        } else {
            const error = await response.json();
            showError(error.message || 'Login failed');
        }
    } catch (error) {
        showError('Login failed. Please try again.');
    }
}

async function handleRegister(event) {
    event.preventDefault();
    
    const username = document.getElementById('registerUsername').value;
    const email = document.getElementById('registerEmail').value;
    const password = document.getElementById('registerPassword').value;
    
    try {
        const response = await fetch(`${API_BASE}/auth/register`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ username, email, password })
        });
        
        if (response.ok) {
            closeModal('registerModal');
            showSuccess('Registration successful! Please login.');
        } else {
            const error = await response.json();
            showError(error.errors ? error.errors.join(', ') : 'Registration failed');
        }
    } catch (error) {
        showError('Registration failed. Please try again.');
    }
}

async function logout() {
    try {
        await fetch(`${API_BASE}/auth/logout`, {
            method: 'POST',
            credentials: 'include'
        });
        
        currentUser = null;
        isAuthenticated = false;
        updateAuthUI();
        hideAddButtons();
        showSuccess('Logged out successfully');
        loadInitialData();
    } catch (error) {
        showError('Logout failed');
    }
}

function hideAddButtons() {
    document.getElementById('addGearBtn').style.display = 'none';
    document.getElementById('addBookBtn').style.display = 'none';
}

// Data Loading Functions
async function loadInitialData() {
    await Promise.all([
        loadSportsGear(),
        loadBooks()
    ]);
}

async function loadSportsGear() {
    try {
        const response = await fetch(`${API_BASE}/sportsgear`);
        const gear = await response.json();
        displaySportsGear(gear);
    } catch (error) {
        showError('Failed to load sports gear');
    }
}

async function loadBooks() {
    try {
        const response = await fetch(`${API_BASE}/books`);
        const books = await response.json();
        displayBooks(books);
    } catch (error) {
        showError('Failed to load books');
    }
}

async function loadRelationships() {
    try {
        const [gearResponse, booksResponse] = await Promise.all([
            fetch(`${API_BASE}/sportsgear`),
            fetch(`${API_BASE}/books`)
        ]);
        
        const gear = await gearResponse.json();
        const books = await booksResponse.json();
        
        populateSelects(gear, books);
        displayCurrentLinks(gear);
    } catch (error) {
        showError('Failed to load relationships');
    }
}

// Display Functions
function displaySportsGear(gear) {
    const container = document.getElementById('gearList');
    
    if (gear.length === 0) {
        container.innerHTML = `
            <div class="empty-state">
                <i class="fas fa-dumbbell"></i>
                <h3>No Sports Gear Found</h3>
                <p>Add some sports gear to get started!</p>
            </div>
        `;
        return;
    }
    
    container.innerHTML = gear.map(item => `
        <div class="item-card">
            <h3>${item.name}</h3>
            <span class="category">${item.category}</span>
            <p>${item.description}</p>
            <div class="status ${item.isAvailable ? 'available' : 'unavailable'}">
                <i class="fas fa-${item.isAvailable ? 'check-circle' : 'times-circle'}"></i>
                ${item.isAvailable ? 'Available' : 'Unavailable'}
            </div>
            ${item.bookLinks && item.bookLinks.length > 0 ? `
                <p><strong>Linked Books:</strong></p>
                <ul>
                    ${item.bookLinks.map(link => `<li>${link.book.title}</li>`).join('')}
                </ul>
            ` : ''}
            <div class="item-actions">
                ${isAuthenticated ? `
                    <button onclick="editGear(${item.id})" class="btn btn-primary">
                        <i class="fas fa-edit"></i> Edit
                    </button>
                    ${currentUser && currentUser.roles && currentUser.roles.includes('Admin') ? `
                        <button onclick="deleteGear(${item.id})" class="btn btn-danger">
                            <i class="fas fa-trash"></i> Delete
                        </button>
                    ` : ''}
                ` : ''}
            </div>
        </div>
    `).join('');
}

function displayBooks(books) {
    const container = document.getElementById('bookList');
    
    if (books.length === 0) {
        container.innerHTML = `
            <div class="empty-state">
                <i class="fas fa-book"></i>
                <h3>No Books Found</h3>
                <p>Add some books to get started!</p>
            </div>
        `;
        return;
    }
    
    container.innerHTML = books.map(item => `
        <div class="item-card">
            <h3>${item.title}</h3>
            <span class="category">${item.category}</span>
            <p><strong>Author:</strong> ${item.author}</p>
            <p><strong>ISBN:</strong> ${item.isbn}</p>
            <div class="status ${item.isAvailable ? 'available' : 'unavailable'}">
                <i class="fas fa-${item.isAvailable ? 'check-circle' : 'times-circle'}"></i>
                ${item.isAvailable ? 'Available' : 'Unavailable'}
            </div>
            ${item.gearLinks && item.gearLinks.length > 0 ? `
                <p><strong>Linked Gear:</strong></p>
                <ul>
                    ${item.gearLinks.map(link => `<li>${link.sportsGear.name}</li>`).join('')}
                </ul>
            ` : ''}
            <div class="item-actions">
                ${isAuthenticated ? `
                    <button onclick="editBook(${item.id})" class="btn btn-primary">
                        <i class="fas fa-edit"></i> Edit
                    </button>
                    ${currentUser && currentUser.roles && currentUser.roles.includes('Admin') ? `
                        <button onclick="deleteBook(${item.id})" class="btn btn-danger">
                            <i class="fas fa-trash"></i> Delete
                        </button>
                    ` : ''}
                ` : ''}
            </div>
        </div>
    `).join('');
}

function populateSelects(gear, books) {
    const gearSelect = document.getElementById('gearSelect');
    const bookSelect = document.getElementById('bookSelect');
    
    gearSelect.innerHTML = '<option value="">Select Sports Gear</option>' +
        gear.map(item => `<option value="${item.id}">${item.name} (${item.category})</option>`).join('');
    
    bookSelect.innerHTML = '<option value="">Select Book</option>' +
        books.map(item => `<option value="${item.id}">${item.title} by ${item.author}</option>`).join('');
}

function displayCurrentLinks(gear) {
    const container = document.getElementById('currentLinks');
    const links = [];
    
    gear.forEach(item => {
        if (item.bookLinks && item.bookLinks.length > 0) {
            item.bookLinks.forEach(link => {
                links.push({
                    gear: item.name,
                    book: link.book.title,
                    gearId: item.id,
                    bookId: link.book.id
                });
            });
        }
    });
    
    if (links.length === 0) {
        container.innerHTML = '<p>No links found. Create some links between gear and books!</p>';
        return;
    }
    
    container.innerHTML = links.map(link => `
        <div class="link-item">
            <h4>${link.gear} ↔ ${link.book}</h4>
            <p>Linked gear and book</p>
            ${isAuthenticated ? `
                <button onclick="unlinkBook(${link.gearId}, ${link.bookId})" class="btn btn-danger">
                    <i class="fas fa-unlink"></i> Unlink
                </button>
            ` : ''}
        </div>
    `).join('');
}

// Form Handlers
async function handleAddGear(event) {
    event.preventDefault();
    
    const gearData = {
        name: document.getElementById('gearName').value,
        description: document.getElementById('gearDescription').value,
        category: document.getElementById('gearCategory').value,
        isAvailable: document.getElementById('gearAvailable').checked
    };
    
    try {
        const response = await fetch(`${API_BASE}/sportsgear`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            credentials: 'include',
            body: JSON.stringify(gearData)
        });
        
        if (response.ok) {
            closeModal('addGearModal');
            document.getElementById('addGearForm').reset();
            showSuccess('Sports gear added successfully!');
            loadSportsGear();
        } else {
            showError('Failed to add sports gear');
        }
    } catch (error) {
        showError('Failed to add sports gear');
    }
}

async function handleAddBook(event) {
    event.preventDefault();
    
    const bookData = {
        title: document.getElementById('bookTitle').value,
        author: document.getElementById('bookAuthor').value,
        isbn: document.getElementById('bookISBN').value,
        category: document.getElementById('bookCategory').value,
        isAvailable: document.getElementById('bookAvailable').checked
    };
    
    try {
        const response = await fetch(`${API_BASE}/books`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            credentials: 'include',
            body: JSON.stringify(bookData)
        });
        
        if (response.ok) {
            closeModal('addBookModal');
            document.getElementById('addBookForm').reset();
            showSuccess('Book added successfully!');
            loadBooks();
        } else {
            showError('Failed to add book');
        }
    } catch (error) {
        showError('Failed to add book');
    }
}

async function handleLinkBook(event) {
    event.preventDefault();
    
    const gearId = document.getElementById('gearSelect').value;
    const bookId = document.getElementById('bookSelect').value;
    
    if (!gearId || !bookId) {
        showError('Please select both gear and book');
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE}/sportsgear/${gearId}/books/${bookId}`, {
            method: 'POST',
            credentials: 'include'
        });
        
        if (response.ok) {
            showSuccess('Book linked to gear successfully!');
            document.getElementById('linkBookForm').reset();
            loadRelationships();
        } else {
            showError('Failed to link book to gear');
        }
    } catch (error) {
        showError('Failed to link book to gear');
    }
}

// Utility Functions
function showSuccess(message) {
    const successDiv = document.createElement('div');
    successDiv.className = 'success';
    successDiv.textContent = message;
    document.body.appendChild(successDiv);
    
    setTimeout(() => {
        successDiv.remove();
    }, 3000);
}

function showError(message) {
    const errorDiv = document.createElement('div');
    errorDiv.className = 'error';
    errorDiv.textContent = message;
    document.body.appendChild(errorDiv);
    
    setTimeout(() => {
        errorDiv.remove();
    }, 5000);
}

// Placeholder functions for edit/delete operations
function editGear(id) {
    showError('Edit functionality not implemented yet');
}

function deleteGear(id) {
    if (confirm('Are you sure you want to delete this sports gear?')) {
        fetch(`${API_BASE}/sportsgear/${id}`, {
            method: 'DELETE',
            credentials: 'include'
        }).then(response => {
            if (response.ok) {
                showSuccess('Sports gear deleted successfully!');
                loadSportsGear();
            } else {
                showError('Failed to delete sports gear');
            }
        }).catch(error => {
            showError('Failed to delete sports gear');
        });
    }
}

function editBook(id) {
    showError('Edit functionality not implemented yet');
}

function deleteBook(id) {
    if (confirm('Are you sure you want to delete this book?')) {
        fetch(`${API_BASE}/books/${id}`, {
            method: 'DELETE',
            credentials: 'include'
        }).then(response => {
            if (response.ok) {
                showSuccess('Book deleted successfully!');
                loadBooks();
            } else {
                showError('Failed to delete book');
            }
        }).catch(error => {
            showError('Failed to delete book');
        });
    }
}

function unlinkBook(gearId, bookId) {
    if (confirm('Are you sure you want to unlink this book from the gear?')) {
        fetch(`${API_BASE}/sportsgear/${gearId}/books/${bookId}`, {
            method: 'DELETE',
            credentials: 'include'
        }).then(response => {
            if (response.ok) {
                showSuccess('Book unlinked successfully!');
                loadRelationships();
            } else {
                showError('Failed to unlink book');
            }
        }).catch(error => {
            showError('Failed to unlink book');
        });
    }
} 