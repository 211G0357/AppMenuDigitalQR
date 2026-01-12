// Script para manejar la instalación de la PWA
let deferredPrompt;

window.addEventListener('beforeinstallprompt', (e) => {
  // Prevenir el prompt automático
  e.preventDefault();
  // Guardar el evento para usarlo después
  deferredPrompt = e;
  
  // Mostrar botón de instalación personalizado
  mostrarBotonInstalacion();
});

function mostrarBotonInstalacion() {
  // Crear botón de instalación si no existe
  if (document.getElementById('pwa-install-btn')) {
    return;
  }

  const btn = document.createElement('button');
  btn.id = 'pwa-install-btn';
  btn.innerHTML = '📱 Instalar App';
  btn.style.cssText = `
    position: fixed;
    bottom: 20px;
    right: 20px;
    padding: 12px 20px;
    background: linear-gradient(90deg, #F7971E 0%, #FFD200 100%);
    color: white;
    border: none;
    border-radius: 25px;
    font-weight: bold;
    cursor: pointer;
    box-shadow: 0 4px 12px rgba(0,0,0,0.3);
    z-index: 1000;
    font-size: 14px;
  `;
  
  btn.addEventListener('click', instalarPWA);
  document.body.appendChild(btn);
}

function instalarPWA() {
  if (!deferredPrompt) {
    return;
  }

  // Mostrar el prompt de instalación
  deferredPrompt.prompt();

  // Esperar a que el usuario responda
  deferredPrompt.userChoice.then((choiceResult) => {
    if (choiceResult.outcome === 'accepted') {
      console.log('Usuario aceptó instalar la PWA');
    } else {
      console.log('Usuario rechazó instalar la PWA');
    }
    
    // Limpiar el prompt
    deferredPrompt = null;
    
    // Ocultar el botón
    const btn = document.getElementById('pwa-install-btn');
    if (btn) {
      btn.remove();
    }
  });
}

// Detectar cuando la app es instalada
window.addEventListener('appinstalled', () => {
  console.log('PWA instalada exitosamente');
  deferredPrompt = null;
  
  // Ocultar el botón si existe
  const btn = document.getElementById('pwa-install-btn');
  if (btn) {
    btn.remove();
  }
  
  // Mostrar mensaje de confirmación
  mostrarMensajeInstalacion();
});

function mostrarMensajeInstalacion() {
  const mensaje = document.createElement('div');
  mensaje.innerHTML = '✓ App instalada correctamente';
  mensaje.style.cssText = `
    position: fixed;
    top: 20px;
    right: 20px;
    padding: 15px 20px;
    background: #2ecc71;
    color: white;
    border-radius: 8px;
    box-shadow: 0 4px 12px rgba(0,0,0,0.3);
    z-index: 1001;
    font-weight: bold;
  `;
  
  document.body.appendChild(mensaje);
  
  setTimeout(() => {
    mensaje.remove();
  }, 3000);
}

// Verificar si la app ya está instalada
if (window.matchMedia('(display-mode: standalone)').matches) {
  console.log('La app está ejecutándose en modo standalone (instalada)');
}
