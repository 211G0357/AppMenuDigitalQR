// Service Worker para PWA
const CACHE_NAME = 'menuapp-v2';
const urlsToCache = [
  '/',
  '/Index.html',
  '/Login.html',
  '/Register.html',
  '/Images/MenuApp-LogoWhite.png',
  '/Images/Background.png',
  '/manifest.json'
];

// Instalación del Service Worker
self.addEventListener('install', (event) => {
  self.skipWaiting(); // Forzar activación inmediata
  event.waitUntil(
    caches.open(CACHE_NAME)
      .then((cache) => {
        console.log('Cache abierto');
        return cache.addAll(urlsToCache);
      })
      .catch((error) => {
        console.error('Error al cachear recursos:', error);
      })
  );
});

// Activación del Service Worker
self.addEventListener('activate', (event) => {
  event.waitUntil(
    caches.keys().then((cacheNames) => {
      return Promise.all(
        cacheNames.map((cacheName) => {
          if (cacheName !== CACHE_NAME) {
            console.log('Eliminando cache antiguo:', cacheName);
            return caches.delete(cacheName);
          }
        })
      );
    }).then(() => self.clients.claim()) // Tomar control de clientes inmediatamente
  );
});

// Estrategia: Network First para documentos (HTML), Cache First para lo demás
self.addEventListener('fetch', (event) => {
  // Ignorar peticiones a APIs
  if (event.request.url.includes('/api/')) {
    return;
  }

  // Estrategia Network First para HTML (Navegación)
  if (event.request.mode === 'navigate' || event.request.destination === 'document') {
    event.respondWith(
      fetch(event.request)
        .then((response) => {
          // Si la respuesta es válida, la guardamos en cache y la devolvemos
          if (!response || response.status !== 200 || response.type !== 'basic') {
            return response;
          }
          const responseToCache = response.clone();
          caches.open(CACHE_NAME)
            .then((cache) => {
              cache.put(event.request, responseToCache);
            });
          return response;
        })
        .catch(() => {
          // Si falla la red, intentamos desde cache
          return caches.match(event.request)
            .then((response) => {
              if (response) return response;
              // Si no está en cache (y falló red), devolver página offline (Index)
              return caches.match('/Index.html');
            });
        })
    );
    return;
  }

  // Estrategia Cache First para recursos estáticos (Imágenes, CSS, JS)
  event.respondWith(
    caches.match(event.request)
      .then((response) => {
        // Cache hit - devolver respuesta del cache
        if (response) {
          return response;
        }

        // Clonar la petición
        const fetchRequest = event.request.clone();

        return fetch(fetchRequest)
          .then((response) => {
            // Chequear si recibimos una respuesta valida
            if (!response || response.status !== 200 || response.type !== 'basic') {
              return response;
            }

            // Clonar la respuesta
            const responseToCache = response.clone();

            caches.open(CACHE_NAME)
              .then((cache) => {
                cache.put(event.request, responseToCache);
              });

            return response;
          })
          .catch((error) => {
            console.log('Fetch fallido a network:', event.request.url);
            // Para imágenes u otros recursos, devolver un 404 o una imagen placeholder
            return new Response('Offline - Resource not found', { status: 404, statusText: 'Offline' });
          });
      })
  );
});

// Manejo de notificaciones push (opcional para futuro)
self.addEventListener('push', (event) => {
  const options = {
    body: event.data ? event.data.text() : 'Nueva notificación',
    icon: '/Images/icon.png',
    badge: '/Images/icon.png',
    vibrate: [200, 100, 200],
    tag: 'menuapp-notification'
  };

  event.waitUntil(
    self.registration.showNotification('MenuApp', options)
  );
});

// Manejo de clics en notificaciones
self.addEventListener('notificationclick', (event) => {
  event.notification.close();

  event.waitUntil(
    clients.openWindow('/')
  );
});
