window.biometriaHelper = {
    isSupported: function () {
        return !!(window.PublicKeyCredential && navigator.credentials);
    },

    base64UrlToUint8Array: function (base64Url) {
        const padding = '='.repeat((4 - (base64Url.length % 4)) % 4);
        const base64 = (base64Url + padding).replace(/-/g, '+').replace(/_/g, '/');
        const rawData = window.atob(base64);
        const output = new Uint8Array(rawData.length);
        for (let i = 0; i < rawData.length; ++i) {
            output[i] = rawData.charCodeAt(i);
        }
        return output;
    },

    arrayBufferToBase64Url: function (buffer) {
        const bytes = new Uint8Array(buffer);
        let str = '';
        for (let i = 0; i < bytes.byteLength; i++) {
            str += String.fromCharCode(bytes[i]);
        }
        return window.btoa(str).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
    },

    registrarHuella: async function (options) {
        if (!this.isSupported()) {
            throw new Error('Este navegador o dispositivo no soporta huella digital (WebAuthn).');
        }

        const publicKey = {
            ...options,
            challenge: this.base64UrlToUint8Array(options.challenge),
            user: {
                ...options.user,
                id: this.base64UrlToUint8Array(options.user.id)
            },
            excludeCredentials: (options.excludeCredentials || []).map(c => ({
                ...c,
                id: this.base64UrlToUint8Array(c.id)
            }))
        };

        const credential = await navigator.credentials.create({ publicKey });
        if (!credential) throw new Error('Registro biométrico cancelado.');

        return {
            id: credential.id,
            rawId: this.arrayBufferToBase64Url(credential.rawId),
            type: credential.type,
            extensions: credential.getClientExtensionResults ? credential.getClientExtensionResults() : {},
            response: {
                attestationObject: this.arrayBufferToBase64Url(credential.response.attestationObject),
                clientDataJSON: this.arrayBufferToBase64Url(credential.response.clientDataJSON)
            }
        };
    },

    autenticarHuella: async function (options) {
        if (!this.isSupported()) {
            throw new Error('Este navegador o dispositivo no soporta huella digital (WebAuthn).');
        }

        const publicKey = {
            ...options,
            challenge: this.base64UrlToUint8Array(options.challenge),
            allowCredentials: (options.allowCredentials || []).map(c => ({
                ...c,
                id: this.base64UrlToUint8Array(c.id)
            }))
        };

        const assertion = await navigator.credentials.get({ publicKey });
        if (!assertion) throw new Error('Autenticación biométrica cancelada.');

        return {
            id: assertion.id,
            rawId: this.arrayBufferToBase64Url(assertion.rawId),
            type: assertion.type,
            extensions: assertion.getClientExtensionResults ? assertion.getClientExtensionResults() : {},
            response: {
                authenticatorData: this.arrayBufferToBase64Url(assertion.response.authenticatorData),
                clientDataJSON: this.arrayBufferToBase64Url(assertion.response.clientDataJSON),
                signature: this.arrayBufferToBase64Url(assertion.response.signature),
                userHandle: assertion.response.userHandle
                    ? this.arrayBufferToBase64Url(assertion.response.userHandle)
                    : null
            }
        };
    }
};
