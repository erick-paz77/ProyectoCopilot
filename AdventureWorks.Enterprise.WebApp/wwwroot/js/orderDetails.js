// Funciones de apoyo para OrderDetails.razor

// Mostrar toast notifications
window.showToast = (message, type = 'info') => {
    const toastContainer = document.querySelector('.toast-container') || createToastContainer();
    const toast = createToast(message, type);
    toastContainer.appendChild(toast);
    
    // Mostrar el toast
    const bsToast = new bootstrap.Toast(toast);
    bsToast.show();
    
    // Remover del DOM después de que se oculte
    toast.addEventListener('hidden.bs.toast', () => {
        toast.remove();
    });
};

function createToastContainer() {
    const container = document.createElement('div');
    container.className = 'toast-container position-fixed top-0 end-0 p-3';
    container.style.zIndex = '1055';
    document.body.appendChild(container);
    return container;
}

function createToast(message, type) {
    const toast = document.createElement('div');
    toast.className = 'toast';
    toast.setAttribute('role', 'alert');
    toast.setAttribute('aria-live', 'assertive');
    toast.setAttribute('aria-atomic', 'true');
    
    const typeConfig = {
        success: { icon: 'fas fa-check-circle', class: 'text-success' },
        error: { icon: 'fas fa-exclamation-circle', class: 'text-danger' },
        warning: { icon: 'fas fa-exclamation-triangle', class: 'text-warning' },
        info: { icon: 'fas fa-info-circle', class: 'text-info' }
    };
    
    const config = typeConfig[type] || typeConfig.info;
    
    toast.innerHTML = `
        <div class="toast-header">
            <i class="${config.icon} ${config.class} me-2"></i>
            <strong class="me-auto">Sistema</strong>
            <small>ahora</small>
            <button type="button" class="btn-close" data-bs-dismiss="toast"></button>
        </div>
        <div class="toast-body">
            ${message}
        </div>
    `;
    
    return toast;
}

// Descargar archivo
window.downloadFile = (filename, content) => {
    const element = document.createElement('a');
    element.setAttribute('href', 'data:text/csv;charset=utf-8,' + encodeURIComponent(content));
    element.setAttribute('download', filename);
    element.style.display = 'none';
    document.body.appendChild(element);
    element.click();
    document.body.removeChild(element);
};

// Animar contadores
window.animateCounters = () => {
    const counters = document.querySelectorAll('.counter');
    counters.forEach(counter => {
        const target = parseInt(counter.getAttribute('data-target'));
        const increment = target / 20;
        let current = 0;
        
        const timer = setInterval(() => {
            current += increment;
            if (current >= target) {
                counter.textContent = target;
                clearInterval(timer);
            } else {
                counter.textContent = Math.ceil(current);
            }
        }, 50);
    });
};

// Smooth scroll mejorado
window.smoothScrollTo = (selector) => {
    const element = document.querySelector(selector);
    if (element) {
        element.scrollIntoView({
            behavior: 'smooth',
            block: 'start'
        });
    }
};

// Función para aplicar skeleton loading
window.showSkeleton = (selector) => {
    const elements = document.querySelectorAll(selector);
    elements.forEach(el => {
        el.classList.add('skeleton');
        el.style.height = '20px';
        el.style.borderRadius = '4px';
    });
};

window.hideSkeleton = (selector) => {
    const elements = document.querySelectorAll(selector);
    elements.forEach(el => {
        el.classList.remove('skeleton');
        el.style.height = '';
        el.style.borderRadius = '';
    });
};