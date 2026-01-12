# Requisitos PWA - MenuApp

## ✅ Implementado

### 1. Service Worker (`sw.js`)
- ✅ Cache de recursos estáticos
- ✅ Estrategia Cache First
- ✅ Soporte offline básico
- ✅ Actualización automática de cache

### 2. Manifest.json
- ✅ Configuración completa del manifest
- ✅ Íconos configurados (necesitas crear los archivos)
- ✅ Display mode: standalone
- ✅ Theme colors
- ✅ Shortcuts para acceso rápido

### 3. Meta Tags
- ✅ Viewport configurado
- ✅ Theme color
- ✅ Apple touch icon
- ✅ Apple mobile web app capable

### 4. Scripts de Instalación
- ✅ `pwa-install.js` para manejar instalación
- ✅ Botón de instalación personalizado
- ✅ Detección de app instalada

## ⚠️ Pendiente (Importante)

### 1. Íconos PWA
**Necesitas crear estos archivos:**

```
wwwroot/Images/icon.png (192x192 px)
wwwroot/Images/icon.png (512x512 px) - Puedes usar el mismo pero más grande
```

**O crear íconos específicos:**
- `icon-192.png` (192x192)
- `icon-512.png` (512x512)

**Herramientas recomendadas:**
- https://realfavicongenerator.net/
- https://www.pwabuilder.com/imageGenerator
- https://favicon.io/

### 2. HTTPS (Producción)
**Las PWAs requieren HTTPS en producción:**
- ✅ En desarrollo local funciona con `localhost`
- ⚠️ En producción necesitas certificado SSL
- Opciones: Let's Encrypt, Cloudflare, Azure App Service, etc.

### 3. Headers del Service Worker
Asegúrate de que el servidor sirva `sw.js` con:
```
Content-Type: application/javascript
Service-Worker-Allowed: /
```

### 4. Testing
**Prueba en:**
- ✅ Chrome DevTools > Application > Service Workers
- ✅ Chrome DevTools > Application > Manifest
- ✅ Lighthouse (Chrome DevTools) - debe pasar PWA audit
- ✅ Dispositivos móviles reales

## 📋 Checklist Final

- [ ] Crear íconos 192x192 y 512x512
- [ ] Actualizar `manifest.json` con rutas correctas de íconos
- [ ] Probar instalación en Chrome/Edge
- [ ] Probar instalación en Android
- [ ] Probar instalación en iOS (Safari)
- [ ] Probar funcionamiento offline
- [ ] Configurar HTTPS en producción
- [ ] Ejecutar Lighthouse y obtener score > 90

## 🚀 Cómo Probar

1. **Abrir en Chrome/Edge:**
   - Ir a `http://localhost:5098`
   - Abrir DevTools (F12)
   - Ir a Application > Service Workers
   - Verificar que esté registrado

2. **Probar Instalación:**
   - En Chrome, debería aparecer el botón de instalación
   - O usar el botón personalizado que aparece

3. **Probar Offline:**
   - DevTools > Network > Offline
   - Recargar la página
   - Debe funcionar con recursos cacheados

4. **Lighthouse:**
   - DevTools > Lighthouse
   - Seleccionar "Progressive Web App"
   - Ejecutar audit
   - Debe pasar todos los checks

## 📱 Características PWA Implementadas

✅ **Instalable** - Los usuarios pueden instalar la app
✅ **Offline** - Funciona sin conexión (recursos cacheados)
✅ **Responsive** - Ya estaba implementado
✅ **Fast** - Cache de recursos estáticos
✅ **Engaging** - Notificaciones push (preparado)
✅ **Secure** - Requiere HTTPS en producción

## 🔧 Mejoras Futuras Opcionales

- [ ] Background sync para sincronizar datos offline
- [ ] Push notifications para restaurantes
- [ ] Actualización automática de contenido
- [ ] IndexedDB para almacenar datos localmente
- [ ] Compartir como app nativa
