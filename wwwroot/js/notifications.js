let notificationsEnabled = localStorage.getItem('pm_notifications_status') !== 'disabled';

function updateBellIcon() {
    const btn = document.getElementById('notificationBell');
    if (!btn) return;
    
    if (notificationsEnabled) {
        btn.classList.remove('btn-bell-off');
    } else {
        btn.classList.add('btn-bell-off');
    }
}

function toggleNotifications() {
    notificationsEnabled = !notificationsEnabled;
    localStorage.setItem('pm_notifications_status', notificationsEnabled ? 'enabled' : 'disabled');
    updateBellIcon();
    
    if (notificationsEnabled) {
        showToast('Notificaciones activadas');
    }
}


function showToast(message, type = 'success') {
    if (!notificationsEnabled && !message.includes('activadas')) return;

    const container = document.getElementById('toastContainer');
    if (!container) return;

    const toast = document.createElement('div');
    toast.className = 'toast-pm';
    
    const color = type === 'success' ? '#28a745' : '#ff0000';
    const icon = type === 'success' ? 'fa-check-circle text-success' : 'fa-exclamation-circle text-danger';
    
    toast.innerHTML = `
        <div class="toast-content">
            <i class="fas ${icon} fa-lg"></i>
            <div class="flex-grow-1">
                <div class="text-dark font-weight-bold small">${message}</div>
            </div>
            <button type="button" class="btn-close ms-auto" style="font-size: 0.7rem;" onclick="this.closest('.toast-pm').remove()"></button>
        </div>
        <div class="toast-progress">
            <div class="toast-bar" style="background: ${color}; width: 100%;"></div>
        </div>
    `;
    
    container.appendChild(toast);
    
    setTimeout(() => {
        toast.classList.add('show');
        const bar = toast.querySelector('.toast-bar');
        if (bar) {
            bar.style.transition = 'width 4s linear';
            bar.style.width = '0%';
        }
    }, 10);
    
    setTimeout(() => {
        if (toast && toast.parentElement) {
            toast.classList.remove('show');
            setTimeout(() => toast.remove(), 400);
        }
    }, 4000);
}

document.addEventListener('DOMContentLoaded', () => {
    updateBellIcon();
    
    const bell = document.getElementById('notificationBell');
    if (bell) {
        bell.onclick = toggleNotifications;
    }
});
