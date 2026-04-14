// Site-wide JavaScript functions

// Toggle sidebar for mobile
function toggleSidebar() {
    const sidebar = document.getElementById('sidebar-wrapper');
    if (sidebar) {
        sidebar.classList.toggle('show');
    }
}

// Initialize sidebar toggle button
document.addEventListener('DOMContentLoaded', function() {
    const sidebarToggle = document.getElementById('sidebarToggle');
    if (sidebarToggle) {
        sidebarToggle.addEventListener('click', toggleSidebar);
    }
});

// Show toast notification
function showToast(message, type) {
    // TODO: Implement toast notification using Bootstrap Toast or custom solution
    console.log(`[${type}] ${message}`);
}

// Confirm action dialog
function confirmAction(message) {
    return confirm(message);
}

// Close all modals
function closeAllModals() {
    const modals = document.querySelectorAll('.modal.show');
    modals.forEach(modal => {
        modal.classList.remove('show');
        modal.style.display = 'none';
    });
}

// Scroll to top
function scrollToTop() {
    window.scrollTo({ top: 0, behavior: 'smooth' });
}
