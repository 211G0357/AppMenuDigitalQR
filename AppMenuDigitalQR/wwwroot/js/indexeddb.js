// Módulo IndexedDB para productos y categorías del usuario Restaurante
const RestaurantDB = {
    dbName: 'RestaurantDB',
    dbVersion: 1,
    db: null,

    // Inicializar la base de datos
    async init() {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open(this.dbName, this.dbVersion);

            request.onerror = () => {
                console.error('Error al abrir IndexedDB:', request.error);
                reject(request.error);
            };

            request.onsuccess = () => {
                this.db = request.result;
                console.log('IndexedDB inicializada correctamente');
                resolve(this.db);
            };

            request.onupgradeneeded = (event) => {
                const db = event.target.result;

                // Crear object store para productos
                if (!db.objectStoreNames.contains('productos')) {
                    const productosStore = db.createObjectStore('productos', { keyPath: 'idProducto', autoIncrement: false });
                    productosStore.createIndex('idCategoria', 'idCategoria', { unique: false });
                    productosStore.createIndex('nombreProducto', 'nombreProducto', { unique: false });
                }

                // Crear object store para categorías
                if (!db.objectStoreNames.contains('categorias')) {
                    const categoriasStore = db.createObjectStore('categorias', { keyPath: 'idCategoria', autoIncrement: false });
                    categoriasStore.createIndex('idMenu', 'idMenu', { unique: false });
                    categoriasStore.createIndex('nombreCategoria', 'nombreCategoria', { unique: false });
                }

                // Crear object store para sincronización (operaciones pendientes)
                if (!db.objectStoreNames.contains('syncQueue')) {
                    const syncStore = db.createObjectStore('syncQueue', { keyPath: 'id', autoIncrement: true });
                    syncStore.createIndex('type', 'type', { unique: false });
                    syncStore.createIndex('status', 'status', { unique: false });
                }

                console.log('Estructura de IndexedDB creada');
            };
        });
    },

    // PRODUCTOS

    // Guardar o actualizar un producto
    async saveProducto(producto) {
        if (!this.db) await this.init();

        // Asegurar que idCategoria sea un número
        const productoToSave = {
            idProducto: producto.idProducto,
            idCategoria: parseInt(producto.idCategoria),
            nombreProducto: producto.nombreProducto,
            descripcion: producto.descripcion,
            precio: producto.precio,
            imagenUrl: producto.imagenUrl,
            lastSync: new Date().toISOString()
        };

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['productos'], 'readwrite');
            const store = transaction.objectStore('productos');
            const request = store.put(productoToSave);

            request.onsuccess = () => {
                console.log('Producto guardado en IndexedDB:', productoToSave);
                resolve(request.result);
            };

            request.onerror = () => {
                console.error('Error al guardar producto:', request.error);
                reject(request.error);
            };
        });
    },

    // Obtener todos los productos
    async getAllProductos() {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['productos'], 'readonly');
            const store = transaction.objectStore('productos');
            const request = store.getAll();

            request.onsuccess = () => {
                resolve(request.result);
            };

            request.onerror = () => {
                console.error('Error al obtener productos:', request.error);
                reject(request.error);
            };
        });
    },

    // Obtener productos por categoría
    async getProductosByCategoria(idCategoria) {
        if (!this.db) await this.init();

        // Asegurar que idCategoria sea un número
        idCategoria = parseInt(idCategoria);

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['productos'], 'readonly');
            const store = transaction.objectStore('productos');
            const index = store.index('idCategoria');
            const request = index.getAll(idCategoria);

            request.onsuccess = () => {
                console.log(`Productos encontrados en IndexedDB para categoría ${idCategoria}:`, request.result);
                resolve(request.result || []);
            };

            request.onerror = () => {
                console.error('Error al obtener productos por categoría:', request.error);
                reject(request.error);
            };
        });
    },

    // Obtener un producto por ID
    async getProductoById(idProducto) {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['productos'], 'readonly');
            const store = transaction.objectStore('productos');
            const request = store.get(idProducto);

            request.onsuccess = () => {
                resolve(request.result);
            };

            request.onerror = () => {
                console.error('Error al obtener producto:', request.error);
                reject(request.error);
            };
        });
    },

    // Eliminar un producto
    async deleteProducto(idProducto) {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['productos'], 'readwrite');
            const store = transaction.objectStore('productos');
            const request = store.delete(idProducto);

            request.onsuccess = () => {
                console.log('Producto eliminado de IndexedDB:', idProducto);
                resolve(true);
            };

            request.onerror = () => {
                console.error('Error al eliminar producto:', request.error);
                reject(request.error);
            };
        });
    },

    // CATEGORIAS

    // Guardar o actualizar una categoría
    async saveCategoria(categoria) {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['categorias'], 'readwrite');
            const store = transaction.objectStore('categorias');
            const request = store.put({
                idCategoria: categoria.idCategoria,
                idMenu: categoria.idMenu,
                nombreCategoria: categoria.nombreCategoria,
                lastSync: new Date().toISOString()
            });

            request.onsuccess = () => {
                console.log('Categoría guardada en IndexedDB:', categoria);
                resolve(request.result);
            };

            request.onerror = () => {
                console.error('Error al guardar categoría:', request.error);
                reject(request.error);
            };
        });
    },

    // Guardar multiples categorias
    async saveCategorias(categorias) {
        if (!this.db) await this.init();

        if (!categorias || categorias.length === 0) {
            return Promise.resolve(true);
        }

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['categorias'], 'readwrite');
            const store = transaction.objectStore('categorias');

            // Limpiar categorias antiguas del mismo menu si existen
            const menuId = categorias[0].idMenu;

            // Primero limpiar las categorias antiguas del mismo menú
            const clearRequest = store.index('idMenu').openCursor(IDBKeyRange.only(menuId));
            const deletePromises = [];

            clearRequest.onsuccess = (event) => {
                const cursor = event.target.result;
                if (cursor) {
                    deletePromises.push(
                        new Promise((res, rej) => {
                            const deleteReq = cursor.delete();
                            deleteReq.onsuccess = () => res();
                            deleteReq.onerror = () => rej(deleteReq.error);
                        })
                    );
                    cursor.continue();
                } else {
                    // Después de limpiar, agregar las nuevas categorías
                    Promise.all(deletePromises).then(() => {
                        const putPromises = categorias.map(categoria => {
                            return new Promise((res, rej) => {
                                const putReq = store.put({
                                    idCategoria: categoria.idCategoria,
                                    idMenu: categoria.idMenu,
                                    nombreCategoria: categoria.nombreCategoria,
                                    lastSync: new Date().toISOString()
                                });
                                putReq.onsuccess = () => res();
                                putReq.onerror = () => rej(putReq.error);
                            });
                        });

                        Promise.all(putPromises).then(() => {
                            console.log('Categorías guardadas en IndexedDB:', categorias.length);
                            resolve(true);
                        }).catch(reject);
                    }).catch(reject);
                }
            };

            clearRequest.onerror = () => {
                reject(clearRequest.error);
            };
        });
    },

    // Obtener todas las categorías
    async getAllCategorias() {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['categorias'], 'readonly');
            const store = transaction.objectStore('categorias');
            const request = store.getAll();

            request.onsuccess = () => {
                resolve(request.result);
            };

            request.onerror = () => {
                console.error('Error al obtener categorías:', request.error);
                reject(request.error);
            };
        });
    },

    // Obtener categorías por menú
    async getCategoriasByMenu(idMenu) {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['categorias'], 'readonly');
            const store = transaction.objectStore('categorias');
            const index = store.index('idMenu');
            const request = index.getAll(idMenu);

            request.onsuccess = () => {
                resolve(request.result);
            };

            request.onerror = () => {
                console.error('Error al obtener categorías por menú:', request.error);
                reject(request.error);
            };
        });
    },

    // Obtener una categoría por ID
    async getCategoriaById(idCategoria) {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['categorias'], 'readonly');
            const store = transaction.objectStore('categorias');
            const request = store.get(idCategoria);

            request.onsuccess = () => {
                resolve(request.result);
            };

            request.onerror = () => {
                console.error('Error al obtener categoría:', request.error);
                reject(request.error);
            };
        });
    },

    // SINCRONIZACION

    // Verificar si hay conexión a internet
    isOnline() {
        return navigator.onLine;
    },

    // Agregar operación a la cola de sincronización
    async addToSyncQueue(type, data, action) {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['syncQueue'], 'readwrite');
            const store = transaction.objectStore('syncQueue');
            const request = store.add({
                type: type, // 'producto', 'categoria'
                action: action, // 'create', 'update', 'delete'
                data: data,
                status: 'pending',
                timestamp: new Date().toISOString()
            });

            request.onsuccess = () => {
                console.log('Operación agregada a la cola de sincronización');
                resolve(request.result);
            };

            request.onerror = () => {
                console.error('Error al agregar a la cola de sincronización:', request.error);
                reject(request.error);
            };
        });
    },

    // Estado de sincronización
    isSyncing: false,

    // Sincronizar con el servidor cuando esté online
    async syncWithServer() {
        if (this.isSyncing) {
            return;
        }

        if (!this.isOnline()) {
            return;
        }

        this.isSyncing = true;

        try {
            if (!this.db) await this.init();

            const token = localStorage.getItem('jwtToken');
            if (!token) {
                console.log('No hay token, no se puede sincronizar');
                return;
            }

            const transaction = this.db.transaction(['syncQueue'], 'readonly');
            const store = transaction.objectStore('syncQueue');
            const index = store.index('status');
            const request = index.getAll('pending');

           
            await new Promise((resolve, reject) => {
                request.onsuccess = async () => {
                    try {
                        const pendingOps = request.result;

                        if (pendingOps.length === 0) {
                            resolve();
                            return;
                        }

                        console.log('\n' + '='.repeat(60));
                        console.log(' INICIANDO SINCRONIZACIÓN');
                        console.log('='.repeat(60));
                        console.log(` Operaciones pendientes: ${pendingOps.length}`);

                        // Ordenar por timestamp para procesar en orden cronológico
                        pendingOps.sort((a, b) => new Date(a.timestamp) - new Date(b.timestamp));

                        for (const op of pendingOps) {
                            try {
                                console.log('\n' + '-'.repeat(60));
                                console.log(` Procesando: ${op.type} - ${op.action}`);
                                console.log(`   ID Cola: ${op.id}`);
                                console.log(`   Producto: "${op.data.nombreProducto || 'N/A'}"`);
                                console.log(`   Temp ID: ${op.data.tempId || 'N/A'}`);

                                await this.processSyncOperation(op, token);
                                await this.updateSyncQueueStatus(op.id, 'completed');

                                console.log(`Sincronizado exitosamente`);
                            } catch (error) {
                                // Si es TypeError o fetch error, es problema de red, usar warn para no alarmar
                                if (error.name === 'TypeError' || error.message.includes('fetch')) {
                                    console.warn(` Error de red en sincronización (se reintentará): ${error.message}`);
                                } else {
                                    console.log(` Error en sincronización:`, error.message);
                                    console.error('   Detalles:', error);
                                }
                            }
                        }

                        console.log('\n' + '='.repeat(60));
                        console.log(' SINCRONIZACIÓN COMPLETADA');
                        console.log('='.repeat(60) + '\n');

                        // Disparar evento personalizado para notificar a la UI que hubo cambios
                        window.dispatchEvent(new CustomEvent('sync-completed'));

                        // Limpiar productos temporales huérfanos después de sincronizar
                        this.cleanupOrphanedTempProducts().catch(err => {
                            console.error(' Error al limpiar productos temporales:', err);
                        });
                        resolve();

                    } catch (innerError) {
                        console.error('Error interno procesando sync:', innerError);
                        resolve(); // Resolver para liberar el lock
                    }
                };

                request.onerror = () => {
                    console.error('Error al leer la cola de sincronización:', request.error);
                    resolve(); // Resolver para liberar el lock
                };
            });

        } catch (error) {
            console.error('Error al sincronizar:', error);
        } finally {
            this.isSyncing = false;
        }
    },

    // Procesar una operación de sincronización
    async processSyncOperation(op, token) {
        const baseUrl = '/api/Productos';

        if (op.type === 'producto') {
            if (op.action === 'create') {
                // Preparar datos sin el tempId para enviar al servidor
                const { tempId, ...productoData } = op.data;

                const response = await fetch(`${baseUrl}/AgregarProducto`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': `Bearer ${token}`
                    },
                    body: JSON.stringify(productoData)
                });

                if (response.ok) {
                    const result = await response.json();
                    console.log(`Servidor respondió: ID=${result.idProducto}`);

                    // Si hay un ID temporal, actualizar el producto en IndexedDB con el ID real
                    if (result.idProducto && tempId) {
                        console.log(`Reemplazando ID temporal ${tempId} → ID real ${result.idProducto}`);
                        // Obtener el producto temporal
                        const productoTemp = await this.getProductoById(tempId);
                        if (productoTemp) {
                            // Eliminar el producto temporal
                            await this.deleteProducto(tempId);
                            // Guardar con el ID real del servidor
                            await this.saveProducto({
                                ...productoTemp,
                                idProducto: result.idProducto
                            });
                            console.log(`IndexedDB actualizado con ID real`);
                        }
                    } else if (result.idProducto) {
                        // Si no hay tempId pero hay resultado, guardar directamente
                        await this.saveProducto({
                            ...productoData,
                            idProducto: result.idProducto
                        });
                    }
                } else {
                    const errorText = await response.text();
                    console.error('Error al crear producto en el servidor:', response.status, errorText);
                    throw new Error('Error al crear producto en el servidor');
                }
            } else if (op.action === 'update') {
                const response = await fetch(`${baseUrl}/EditarProducto`, {
                    method: 'PUT',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': `Bearer ${token}`
                    },
                    body: JSON.stringify(op.data)
                });

                if (!response.ok) {
                    throw new Error('Error al actualizar producto en el servidor');
                }
            } else if (op.action === 'delete') {
                const response = await fetch(`${baseUrl}/EliminarProducto`, {
                    method: 'DELETE',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': `Bearer ${token}`
                    },
                    body: JSON.stringify({ idProducto: op.data.idProducto })
                });

                if (!response.ok) {
                    throw new Error('Error al eliminar producto en el servidor');
                }
            }
        }
    },

    // Actualizar el estado de una operación en la cola de sincronización
    async updateSyncQueueStatus(id, status) {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['syncQueue'], 'readwrite');
            const store = transaction.objectStore('syncQueue');
            const getRequest = store.get(id);

            getRequest.onsuccess = () => {
                const op = getRequest.result;
                if (op) {
                    op.status = status;
                    const putRequest = store.put(op);
                    putRequest.onsuccess = () => resolve();
                    putRequest.onerror = () => reject(putRequest.error);
                } else {
                    resolve();
                }
            };

            getRequest.onerror = () => reject(getRequest.error);
        });
    },

    // Limpiar operaciones completadas de la cola
    async clearCompletedSyncQueue() {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            const transaction = this.db.transaction(['syncQueue'], 'readwrite');
            const store = transaction.objectStore('syncQueue');
            const index = store.index('status');
            const request = index.openCursor(IDBKeyRange.only('completed'));

            request.onsuccess = (event) => {
                const cursor = event.target.result;
                if (cursor) {
                    cursor.delete();
                    cursor.continue();
                } else {
                    resolve();
                }
            };

            request.onerror = () => reject(request.error);
        });
    },

    // Obtener operaciones pendientes
    async getPendingOperations() {
        if (!this.db) await this.init();

        return new Promise((resolve, reject) => {
            // Usamos una nueva transacción para asegurar consistencia
            const transaction = this.db.transaction(['syncQueue'], 'readonly');
            const store = transaction.objectStore('syncQueue');
            const index = store.index('status');
            const request = index.getAll('pending');

            request.onsuccess = () => {
                resolve(request.result || []);
            };

            request.onerror = () => {
                console.error('Error al obtener operaciones pendientes:', request.error);
                resolve([]); // Retornar vacío en caso de error para no romper el flujo
            };
        });
    },

    // Procesar lista de productos del servidor considerando operaciones pendientes (Smart Merge)
    async processServerProducts(serverProducts) {
        console.log('Iniciando Smart Merge de productos...');
        const pendingOps = await this.getPendingOperations();

        // Filtrar operaciones de productos
        const pendingProductOps = pendingOps.filter(op => op.type === 'producto');

        // Crear sets de IDs para búsqueda rápida
        const pendingDeletes = new Set(
            pendingProductOps
                .filter(op => op.action === 'delete')
                .map(op => op.data.idProducto)
        );

        const pendingUpdates = new Map(
            pendingProductOps
                .filter(op => op.action === 'update')
                .map(op => [op.data.idProducto, op.data])
        );

        console.log(`Pendientes de eliminar: ${pendingDeletes.size}, Pendientes de actualizar: ${pendingUpdates.size}`);

        // Procesar productos del servidor
        for (const serverProd of serverProducts) {
            // Caso 1: Si hay un DELETE pendiente para este producto, NO lo guardamos
            if (pendingDeletes.has(serverProd.idProducto)) {
                console.log(`Omitiendo guardado de producto ${serverProd.idProducto} (pendiente de eliminación)`);
                // Asegurarnos de que esté borrado en DB local también
                await this.deleteProducto(serverProd.idProducto);
                continue;
            }

            // Caso 2: Si hay un UPDATE pendiente, podríamos fusionar o mantener el local
            if (pendingUpdates.has(serverProd.idProducto)) {
                console.log(`Omitiendo sobreescritura de producto ${serverProd.idProducto} (pendiente de actualización)`);
                // No hacemos 'put' con los datos del servidor para no pisar los cambios locales
                // El cambio local ya debería estar en IndexedDB
                continue;
            }

            // Caso 3: Sin conflictos, guardar datos del servidor
            await this.saveProducto(serverProd);
        }

       

        console.log('Smart Merge completado.');
        return true;
    },

    // Limpiar productos temporales (que ya no están en la cola de sincronización)
    async cleanupOrphanedTempProducts() {
        if (!this.db) await this.init();

        console.log('\n' + '='.repeat(60));
        console.log(' LIMPIEZA DE PRODUCTOS TEMPORALES');
        console.log('='.repeat(60));

        try {
            // Obtener todos los productos
            const allProducts = await this.getAllProductos();

            // Filtrar productos con IDs temporales (negativos)
            const tempProducts = allProducts.filter(p => p.idProducto < 0);

            if (tempProducts.length === 0) {
                console.log('No hay productos temporales huérfanos');
                console.log('='.repeat(60) + '\n');
                return;
            }

            console.log(`Productos temporales encontrados: ${tempProducts.length}`);

            // Obtener operaciones pendientes
            const pendingOps = await this.getPendingOperations();
            const pendingProductOps = pendingOps.filter(op => op.type === 'producto' && op.action === 'create');

            // Crear un Set de tempIds que están en la cola
            const pendingTempIds = new Set(
                pendingProductOps
                    .filter(op => op.data.tempId)
                    .map(op => op.data.tempId)
            );

            console.log(` Productos en cola de sincronización: ${pendingTempIds.size}`);

            // Eliminar productos temporales que NO están en la cola
            let cleanedCount = 0;
            for (const tempProduct of tempProducts) {
                if (!pendingTempIds.has(tempProduct.idProducto)) {
                    console.log(`Eliminando huérfano: ${tempProduct.idProducto} - "${tempProduct.nombreProducto}"`);
                    await this.deleteProducto(tempProduct.idProducto);
                    cleanedCount++;
                }
            }

            console.log(`\n Limpieza completada: ${cleanedCount} productos eliminados`);
            console.log('='.repeat(60) + '\n');
        } catch (error) {
            console.error('Error al limpiar productos temporales:', error);
        }
    }
};

// Inicializar IndexedDB cuando se carga el módulo
RestaurantDB.init().then(() => {
    // Sincronizar al cargar si hay conexión
    if (RestaurantDB.isOnline()) {
        console.log('Conexión disponible, sincronizando al iniciar...');
        RestaurantDB.syncWithServer();
    }
}).catch(console.error);

// Sincronizar cuando se detecta conexión
window.addEventListener('online', () => {
    console.log('Conexión restablecida, sincronizando...');
    RestaurantDB.syncWithServer();
});

// Inicializar sincronización periódica (cada 30 segundos si está online) 
//lo cambie a cada 1 segundo para pruebas más rápidas
setInterval(() => {
    if (RestaurantDB.isOnline()) {
        RestaurantDB.syncWithServer();
    }
}, 1000);

// Sincronizar también cuando la página gana foco (usuario vuelve a la pestaña)
document.addEventListener('visibilitychange', () => {
    if (!document.hidden && RestaurantDB.isOnline()) {
        console.log('Página visible, sincronizando...');
        RestaurantDB.syncWithServer();
    }
});
