// JavaScript Interop functions for Blazor

window.blazorInterop = {
    // Show alert
    showAlert: function(message) {
        alert(message);
    },

    // Confirm dialog
    confirm: function(message) {
        return confirm(message);
    },

    // Console log
    log: function(message) {
        console.log(message);
    },

    // Focus element by ID
    focusElement: function(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.focus();
        }
    },

    // Get local storage item
    getLocalStorage: function(key) {
        return localStorage.getItem(key);
    },

    // Set local storage item
    setLocalStorage: function(key, value) {
        localStorage.setItem(key, value);
    },

    // Remove local storage item
    removeLocalStorage: function(key) {
        localStorage.removeItem(key);
    },

    // Scroll to element
    scrollToElement: function(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.scrollIntoView({ behavior: 'smooth' });
        }
    },

    // Toggle Bootstrap dropdown
    toggleDropdown: function(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            const dropdown = new bootstrap.Dropdown(element);
            dropdown.toggle();
        }
    },

    // Sidebar helpers
    getSidebarWidth: function() {
        const w = localStorage.getItem('sidebarWidth');
        return w ? parseInt(w, 10) : null;
    },

    setSidebarWidth: function(width) {
        localStorage.setItem('sidebarWidth', width);
        const el = document.getElementById('sidebar');
        if (el) el.style.width = width + 'px';
    },

    // Store dotnet ref for global calls
    _sidebarDotNetRef: null,

    registerSidebarDotNet: function(dotNetRef) {
        window.blazorInterop._sidebarDotNetRef = dotNetRef;
    },

    toggleSidebar: function() {
        const el = document.getElementById('sidebar');
        if (!el) return;
        const currentWidth = el.offsetWidth;
        const collapsedWidth = 64;
        const expandedWidth = localStorage.getItem('sidebarWidth') ? parseInt(localStorage.getItem('sidebarWidth'), 10) : 260;
        if (currentWidth > collapsedWidth) {
            // collapse
            el.style.width = collapsedWidth + 'px';
            localStorage.setItem('sidebarCollapsed', '1');
            // notify dotnet
            if (window.blazorInterop._sidebarDotNetRef) {
                try { window.blazorInterop._sidebarDotNetRef.invokeMethodAsync('SetSidebarWidth', collapsedWidth); } catch (e) { console.error(e); }
            }
        } else {
            // expand to stored or default
            el.style.width = expandedWidth + 'px';
            localStorage.setItem('sidebarCollapsed', '0');
            if (window.blazorInterop._sidebarDotNetRef) {
                try { window.blazorInterop._sidebarDotNetRef.invokeMethodAsync('SetSidebarWidth', expandedWidth); } catch (e) { console.error(e); }
            }
        }
    },

    startSidebarResize: function(sidebarId, dotNetRef, startX) {
        const sidebar = document.getElementById(sidebarId);
        if (!sidebar) return;

        let sX = startX || 0;
        let startWidth = sidebar.offsetWidth;

        function onPointerMove(e) {
            const clientX = e.clientX !== undefined ? e.clientX : (e.touches && e.touches[0] && e.touches[0].clientX) || 0;
            const dx = clientX - sX;
            let newWidth = startWidth + dx;
            newWidth = Math.max(120, Math.min(800, newWidth));
            sidebar.style.width = newWidth + 'px';
            if (dotNetRef) {
                try { dotNetRef.invokeMethodAsync('SetSidebarWidth', newWidth); } catch (err) { console.error(err); }
            }
        }

        function onPointerUp(e) {
            document.removeEventListener('pointermove', onPointerMove);
            document.removeEventListener('pointerup', onPointerUp);
            localStorage.setItem('sidebarWidth', sidebar.offsetWidth);
            // ensure dotnet ref registered too
            if (window.blazorInterop._sidebarDotNetRef == null && dotNetRef) window.blazorInterop._sidebarDotNetRef = dotNetRef;
        }

        startWidth = sidebar.offsetWidth;
        sX = startX || 0;

        document.addEventListener('pointermove', onPointerMove);
        document.addEventListener('pointerup', onPointerUp);
    }
};
