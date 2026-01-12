// Helper para decodificar JWT tokens
function decodeJWT(token) {
    try {
        // Un JWT tiene 3 partes separadas por puntos: header.payload.signature
        const parts = token.split('.');
        if (parts.length !== 3) {
            throw new Error('Token inválido');
        }

        // Decodificar el payload (segunda parte)
        const payload = parts[1];
        
        // Reemplazar caracteres URL-safe
        const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
        
        // Decodificar base64
        const jsonPayload = decodeURIComponent(
            atob(base64)
                .split('')
                .map(function(c) {
                    return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
                })
                .join('')
        );

        return JSON.parse(jsonPayload);
    } catch (error) {
        console.error('Error al decodificar JWT:', error);
        return null;
    }
}

// Obtener el rol del usuario desde el token
function getUserRole(token) {
    const decoded = decodeJWT(token);
    if (!decoded) {
        console.warn('No se pudo decodificar el token');
        return null;
    }

    console.log('Token decodificado:', decoded);
    console.log('Todas las claves del token:', Object.keys(decoded));

    // El rol puede estar en diferentes claims dependiendo de cómo se genere
    // ClaimTypes.Role se traduce a este formato en JWT
    // Buscar en todas las posibles ubicaciones
    let role = decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
    
    if (!role) {
        role = decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role'];
    }
    
    if (!role) {
        // Buscar cualquier clave que contenga "role" (case insensitive)
        const keys = Object.keys(decoded);
        const roleKey = keys.find(key => key.toLowerCase().includes('role'));
        if (roleKey) {
            role = decoded[roleKey];
            console.log('Rol encontrado en clave:', roleKey, '=', role);
        }
    }
    
    if (!role) {
        // Intentar con variaciones comunes
        role = decoded['role'] || decoded['Role'] || decoded['rol'] || decoded['ROLE'];
    }

    // Debug: mostrar todos los claims disponibles si no se encontró el rol
    if (!role) {
        console.warn('No se encontró el rol en el token');
        console.log('Claims disponibles en el token:', Object.keys(decoded));
        console.log('Token decodificado completo:', decoded);
    } else {
        console.log('Rol encontrado:', role);
    }

    return role;
}

// Obtener el ID del usuario desde el token
function getUserId(token) {
    const decoded = decodeJWT(token);
    if (!decoded) {
        return null;
    }

    return decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ||
           decoded['nameid'] ||
           decoded['sub'] ||
           decoded['userId'] ||
           null;
}

// Obtener el email del usuario desde el token
function getUserEmail(token) {
    const decoded = decodeJWT(token);
    if (!decoded) {
        return null;
    }

    return decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] ||
           decoded['email'] ||
           decoded['Email'] ||
           null;
}

// Verificar si el token está expirado
function isTokenExpired(token) {
    const decoded = decodeJWT(token);
    if (!decoded || !decoded.exp) {
        return true;
    }

    const expirationDate = new Date(decoded.exp * 1000); // exp está en segundos
    return expirationDate < new Date();
}
